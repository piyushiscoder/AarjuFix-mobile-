using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AarjuFix.Mobile.Models;

namespace AarjuFix.Mobile.Services;

public class ApiResult<T>
{
    public T? Value { get; private init; }
    public string? Error { get; private init; }
    public bool Ok => Error == null;

    // The admin login is missing or no longer valid; the app should ask for the password again
    public bool IsUnauthorized { get; private init; }

    public static ApiResult<T> Success(T value) => new() { Value = value };
    public static ApiResult<T> Fail(string error) => new() { Error = error };
    public static ApiResult<T> Unauthorized(string error) => new() { Error = error, IsUnauthorized = true };
}

// Talks to the website's /api endpoints.
public class ApiClient
{
    public const string NetworkError = "Could not reach AarjuFix. Check your internet connection and try again.";
    public const string SessionExpired = "Your admin login has expired. Please log in again.";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    // ---------- Customer screens ----------

    public Task<ApiResult<HomeResponse>> GetHomeAsync(string? citySlug, CancellationToken ct = default) =>
        GetAsync<HomeResponse>($"api/home?city={Uri.EscapeDataString(citySlug ?? "")}", ct);

    public Task<ApiResult<ServiceDetailResponse>> GetServiceAsync(string slug, string? citySlug, CancellationToken ct = default) =>
        GetAsync<ServiceDetailResponse>(
            $"api/services/{Uri.EscapeDataString(slug)}?city={Uri.EscapeDataString(citySlug ?? "")}", ct);

    public Task<ApiResult<SearchResponse>> SearchAsync(string query, CancellationToken ct = default) =>
        GetAsync<SearchResponse>($"api/search?q={Uri.EscapeDataString(query)}", ct);

    public Task<ApiResult<BookingResponse>> BookAsync(BookingRequest request, CancellationToken ct = default) =>
        PostAsync<BookingResponse>("api/bookings", request, ct);

    public Task<ApiResult<MessageResponse>> SendFeedbackAsync(FeedbackRequest request, CancellationToken ct = default) =>
        PostAsync<MessageResponse>("api/feedback", request, ct);

    // ---------- Admin screens (need the token from AdminLoginAsync) ----------

    public async Task<ApiResult<AdminTokenResponse>> AdminLoginAsync(string username, string password, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/admin/login")
        {
            Content = JsonContent.Create(new AdminLoginRequest { Username = username, Password = password }, options: Json)
        };
        var result = await SendAsync<AdminTokenResponse>(request, ct);

        // A wrong password is not an expired session: show the server's message instead
        return result.IsUnauthorized ? ApiResult<AdminTokenResponse>.Fail("Invalid username or password.") : result;
    }

    public Task<ApiResult<AdminMe>> AdminMeAsync(string token, CancellationToken ct = default) =>
        SendAsync<AdminMe>(Authorized(HttpMethod.Get, "api/admin/me", token), ct);

    public Task<ApiResult<AdminDashboard>> AdminDashboardAsync(string token, CancellationToken ct = default) =>
        SendAsync<AdminDashboard>(Authorized(HttpMethod.Get, "api/admin/dashboard", token), ct);

    public Task<ApiResult<AdminBookingsResponse>> AdminBookingsAsync(string token, string? status, CancellationToken ct = default) =>
        SendAsync<AdminBookingsResponse>(
            Authorized(HttpMethod.Get, $"api/admin/bookings?status={Uri.EscapeDataString(status ?? "")}", token), ct);

    public Task<ApiResult<AdminBooking>> AdminSetBookingStatusAsync(string token, int id, string status, CancellationToken ct = default)
    {
        var request = Authorized(HttpMethod.Post, $"api/admin/bookings/{id}/status", token);
        request.Content = JsonContent.Create(new AdminStatusRequest { Status = status }, options: Json);
        return SendAsync<AdminBooking>(request, ct);
    }

    public Task<ApiResult<AdminFeedbackResponse>> AdminFeedbackAsync(string token, CancellationToken ct = default) =>
        SendAsync<AdminFeedbackResponse>(Authorized(HttpMethod.Get, "api/admin/feedback", token), ct);

    private static HttpRequestMessage Authorized(HttpMethod method, string url, string token)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    // ---------- Plumbing ----------

    private Task<ApiResult<T>> GetAsync<T>(string url, CancellationToken ct) =>
        SendAsync<T>(new HttpRequestMessage(HttpMethod.Get, url), ct);

    private Task<ApiResult<T>> PostAsync<T>(string url, object body, CancellationToken ct) =>
        SendAsync<T>(new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body, options: Json) }, ct);

    private async Task<ApiResult<T>> SendAsync<T>(HttpRequestMessage request, CancellationToken ct)
    {
        try
        {
            using (request)
            using (var response = await _http.SendAsync(request, ct))
                return await ReadAsync<T>(response, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ApiResult<T>.Fail(NetworkError);
        }
    }

    private static async Task<ApiResult<T>> ReadAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
        {
            var value = await response.Content.ReadFromJsonAsync<T>(Json, ct);
            return value == null ? ApiResult<T>.Fail(NetworkError) : ApiResult<T>.Success(value);
        }

        switch (response.StatusCode)
        {
            case HttpStatusCode.Unauthorized:
                return ApiResult<T>.Unauthorized(SessionExpired);

            case HttpStatusCode.TooManyRequests:
                return ApiResult<T>.Fail("Too many attempts. Please wait a minute and try again.");

            case HttpStatusCode.NotFound:
                return ApiResult<T>.Fail("This service is not available right now.");

            case HttpStatusCode.BadRequest:
                // ASP.NET Core validation errors: { "errors": { "Phone": ["Phone is not valid"] } }
                var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>(Json, ct);
                var messages = problem?.Errors?.SelectMany(e => e.Value).Distinct().ToList();
                if (messages is { Count: > 0 })
                    return ApiResult<T>.Fail(string.Join("\n", messages));
                break;
        }

        return ApiResult<T>.Fail("Something went wrong on our side. Please try again in a moment.");
    }

    private class ValidationProblem
    {
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
