using System.Collections.ObjectModel;
using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AarjuFix.Mobile.ViewModels;

// Shared by the admin screens: loading flags, errors and what to do when the login has expired.
public abstract partial class AdminViewModelBase : ObservableObject
{
    protected readonly ApiClient Api;
    protected readonly AdminSession Session;

    protected AdminViewModelBase(ApiClient api, AdminSession session)
    {
        Api = api;
        Session = session;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowSpinner))]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowSpinner))]
    private bool isRefreshing;

    public bool ShowSpinner => IsBusy && !IsRefreshing;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? error;

    public bool HasError => Error != null;

    // Returns false (and shows the login screen) when there is no valid admin login
    protected async Task<bool> EnsureLoggedInAsync()
    {
        await Session.LoadAsync();
        if (Session.IsLoggedIn)
            return true;

        await Shell.Current.GoToAsync($"//more/{Routes.AdminLogin}");
        return false;
    }

    // Handles a failed call; an expired login sends the admin back to the login screen
    protected async Task ShowFailureAsync<T>(ApiResult<T> result)
    {
        if (!result.IsUnauthorized)
        {
            Error = result.Error;
            return;
        }

        Session.SignOut();
        await Shell.Current.DisplayAlertAsync("Please log in", ApiClient.SessionExpired, "OK");
        await Shell.Current.GoToAsync($"//more/{Routes.AdminLogin}");
    }
}

// ---------- Login ----------

public partial class AdminLoginViewModel : ObservableObject
{
    private readonly ApiClient _api;
    private readonly AdminSession _session;

    public AdminLoginViewModel(ApiClient api, AdminSession session)
    {
        _api = api;
        _session = session;
    }

    [ObservableProperty]
    private string username = "";

    [ObservableProperty]
    private string password = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowPasswordText))]
    private bool isPasswordHidden = true;

    public string ShowPasswordText => IsPasswordHidden ? "Show" : "Hide";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? error;

    public bool HasError => Error != null;

    [RelayCommand]
    private void TogglePassword() => IsPasswordHidden = !IsPasswordHidden;

    [RelayCommand]
    private async Task LoginAsync()
    {
        Error = null;
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrEmpty(Password))
        {
            Error = "Please enter your username and password.";
            return;
        }

        IsBusy = true;
        try
        {
            var login = await _api.AdminLoginAsync(Username.Trim(), Password);
            if (!login.Ok)
            {
                Error = login.Error;
                return;
            }

            var token = login.Value!.AccessToken;
            var me = await _api.AdminMeAsync(token);
            if (!me.Ok)
            {
                Error = me.Error;
                return;
            }

            await _session.SignInAsync(token, me.Value!.Username, me.Value.RoleName);
            Password = "";

            // Replace the login screen with the dashboard, so Back returns to "More"
            await Shell.Current.GoToAsync($"../{Routes.AdminDashboard}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}

// ---------- Bookings (one card) ----------

public partial class BookingCardViewModel : ObservableObject
{
    public BookingCardViewModel(AdminBooking booking, Func<BookingCardViewModel, Task> changeStatus)
    {
        Booking = booking;
        status = booking.Status;
        ChangeStatusCommand = new AsyncRelayCommand(() => changeStatus(this));
    }

    public AdminBooking Booking { get; private set; }

    public int Id => Booking.Id;
    public string Name => Booking.Name;
    public string Phone => Booking.Phone;
    public string Email => Booking.Email;
    public string Service => string.IsNullOrWhiteSpace(Booking.Service) ? "General enquiry" : Booking.Service!;
    public string Message => Booking.Message;
    public string NumberText => $"#{Booking.Id}";
    public string DateText => Booking.CreatedAt.ToString("dd MMM yyyy, hh:mm tt");

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusColor))]
    private string status;

    // Fixed colours that read well on both themes (white text on top)
    public Color StatusColor => Status switch
    {
        "New" => Color.FromArgb("#2F80ED"),
        "Confirmed" => Color.FromArgb("#E8892E"),
        "Completed" => Color.FromArgb("#27AE60"),
        _ => Color.FromArgb("#8A8F98")
    };

    public IAsyncRelayCommand ChangeStatusCommand { get; }

    public void Update(AdminBooking booking)
    {
        Booking = booking;
        Status = booking.Status;
    }

    [RelayCommand]
    private void Call()
    {
        if (PhoneDialer.Default.IsSupported)
            PhoneDialer.Default.Open(Phone);
    }

    [RelayCommand]
    private Task WhatsApp() => Launcher.Default.OpenAsync($"https://wa.me/{WhatsAppNumber(Phone)}");

    // "98765 43210" -> "919876543210" (India); numbers with a country code are kept as they are
    public static string WhatsAppNumber(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length == 11 && digits.StartsWith('0'))
            digits = digits[1..];
        return digits.Length == 10 ? "91" + digits : digits;
    }
}

// ---------- Dashboard ----------

public partial class AdminDashboardViewModel : AdminViewModelBase
{
    public AdminDashboardViewModel(ApiClient api, AdminSession session) : base(api, session)
    {
    }

    public ObservableCollection<BookingCardViewModel> Recent { get; } = new();

    [ObservableProperty]
    private string greeting = "";

    [ObservableProperty]
    private int totalBookings;

    [ObservableProperty]
    private int newBookings;

    [ObservableProperty]
    private int totalFeedback;

    [ObservableProperty]
    private string avgRatingText = "–";

    [ObservableProperty]
    private int serviceCount;

    [ObservableProperty]
    private int cityCount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowNoRecent))]
    private bool hasRecent;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowNoRecent))]
    private bool isLoaded;

    public bool ShowNoRecent => IsLoaded && !HasRecent;

    public async Task EnsureLoadedAsync()
    {
        if (!await EnsureLoggedInAsync())
            return;

        Greeting = $"Hi {Session.Username} 👋  ·  {Session.RoleName}";
        await LoadAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadAsync();
        IsRefreshing = false;
    }

    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Error = null;
        var result = await Api.AdminDashboardAsync(Session.Token!);
        IsBusy = false;

        if (!result.Ok)
        {
            await ShowFailureAsync(result);
            return;
        }

        var d = result.Value!;
        TotalBookings = d.TotalBookings;
        NewBookings = d.NewBookings;
        TotalFeedback = d.TotalFeedback;
        AvgRatingText = d.TotalFeedback == 0 ? "–" : $"{d.AvgRating:0.0} ★";
        ServiceCount = d.ServiceCount;
        CityCount = d.CityCount;
        Recent.ReplaceWith(d.RecentBookings.Select(b => new BookingCardViewModel(b, _ => OpenBookings(null))));
        HasRecent = Recent.Count > 0;
        IsLoaded = true;
    }

    [RelayCommand]
    private Task OpenBookings(string? status) =>
        Shell.Current.GoToAsync(Routes.AdminBookings, new Dictionary<string, object> { ["status"] = status ?? "" });

    [RelayCommand]
    private Task OpenFeedback() => Shell.Current.GoToAsync(Routes.AdminFeedback);

    [RelayCommand]
    private async Task Logout()
    {
        if (!await Shell.Current.DisplayAlertAsync("Log out", "Log out of the admin account on this phone?", "Log out", "Cancel"))
            return;

        Session.SignOut();
        await Shell.Current.GoToAsync("..");
    }
}

// ---------- Bookings list ----------

public partial class StatusFilterViewModel : ObservableObject
{
    public StatusFilterViewModel(string? status, string label, Action<StatusFilterViewModel> select)
    {
        Status = status;
        Label = label;
        SelectCommand = new RelayCommand(() => select(this));
    }

    public string? Status { get; }
    public string Label { get; }
    public IRelayCommand SelectCommand { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotSelected))]
    private bool isSelected;

    public bool IsNotSelected => !IsSelected;
}

public partial class AdminBookingsViewModel : AdminViewModelBase, IQueryAttributable
{
    private static readonly string[] AllStatuses = { "New", "Confirmed", "Completed", "Cancelled" };

    private string? _status;

    public AdminBookingsViewModel(ApiClient api, AdminSession session) : base(api, session)
    {
        Filters = new ObservableCollection<StatusFilterViewModel>(
            new[] { new StatusFilterViewModel(null, "All", Select) }
                .Concat(AllStatuses.Select(s => new StatusFilterViewModel(s, s, Select))));
        MarkSelected();
    }

    public ObservableCollection<StatusFilterViewModel> Filters { get; }
    public ObservableCollection<BookingCardViewModel> Bookings { get; } = new();

    [ObservableProperty]
    private string summary = "";

    [ObservableProperty]
    private bool isEmpty;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("status", out var value))
            _status = string.IsNullOrEmpty(value as string) ? null : (string)value;
        MarkSelected();
    }

    public async Task EnsureLoadedAsync()
    {
        if (await EnsureLoggedInAsync())
            await LoadAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadAsync();
        IsRefreshing = false;
    }

    private async void Select(StatusFilterViewModel filter)
    {
        if (filter.Status == _status)
            return;

        _status = filter.Status;
        MarkSelected();
        await LoadAsync();
    }

    private void MarkSelected()
    {
        foreach (var f in Filters)
            f.IsSelected = f.Status == _status;
    }

    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Error = null;
        var result = await Api.AdminBookingsAsync(Session.Token!, _status);
        IsBusy = false;

        if (!result.Ok)
        {
            await ShowFailureAsync(result);
            return;
        }

        Bookings.ReplaceWith(result.Value!.Bookings.Select(b => new BookingCardViewModel(b, ChangeStatusAsync)));
        IsEmpty = Bookings.Count == 0;
        var count = Bookings.Count;
        Summary = $"{count} {(count == 1 ? "booking" : "bookings")}" + (_status == null ? "" : $" · {_status}");
    }

    private async Task ChangeStatusAsync(BookingCardViewModel card)
    {
        var choices = AllStatuses.Where(s => s != card.Status).ToArray();
        var picked = await Shell.Current.DisplayActionSheetAsync(
            $"Booking {card.NumberText} · {card.Name}", "Cancel", null, choices);
        if (picked == null || !choices.Contains(picked))
            return;

        var result = await Api.AdminSetBookingStatusAsync(Session.Token!, card.Id, picked);
        if (!result.Ok)
        {
            await ShowFailureAsync(result);
            if (Error != null)
                await Shell.Current.DisplayAlertAsync("Could not update", Error, "OK");
            return;
        }

        card.Update(result.Value!);

        // Under a status filter the booking no longer belongs in this list
        if (_status != null && card.Status != _status)
        {
            Bookings.Remove(card);
            IsEmpty = Bookings.Count == 0;
        }
    }
}

// ---------- Feedback list ----------

public class FeedbackCardViewModel
{
    public FeedbackCardViewModel(AdminFeedback feedback)
    {
        Feedback = feedback;
    }

    public AdminFeedback Feedback { get; }

    public string Name => Feedback.Name;
    public string Message => Feedback.Message;
    public string EmailText => string.IsNullOrWhiteSpace(Feedback.Email) ? "" : "  ·  " + Feedback.Email;
    public string Stars => new string('★', Math.Clamp(Feedback.Rating, 0, 5)) + new string('☆', 5 - Math.Clamp(Feedback.Rating, 0, 5));
    public string DateText => Feedback.CreatedAt.ToString("dd MMM yyyy, hh:mm tt");
    public string SourceText => Feedback.PageUrl == "mobile-app" ? "📱 App" : "🌐 Website";
}

public partial class AdminFeedbackViewModel : AdminViewModelBase
{
    public AdminFeedbackViewModel(ApiClient api, AdminSession session) : base(api, session)
    {
    }

    public ObservableCollection<FeedbackCardViewModel> Items { get; } = new();

    [ObservableProperty]
    private string summary = "";

    [ObservableProperty]
    private bool isEmpty;

    public async Task EnsureLoadedAsync()
    {
        if (await EnsureLoggedInAsync())
            await LoadAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadAsync();
        IsRefreshing = false;
    }

    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Error = null;
        var result = await Api.AdminFeedbackAsync(Session.Token!);
        IsBusy = false;

        if (!result.Ok)
        {
            await ShowFailureAsync(result);
            return;
        }

        var r = result.Value!;
        Items.ReplaceWith(r.Feedback.Select(f => new FeedbackCardViewModel(f)));
        IsEmpty = Items.Count == 0;
        Summary = r.Count == 0 ? "No feedback yet" : $"{r.Count} reviews · average {r.AvgRating:0.0} ★";
    }
}
