namespace AarjuFix.Mobile.Models;

// These classes mirror the JSON of the website's admin API
// (AARJU/Controllers/AdminApiController.cs, /api/admin).

public class AdminLoginRequest
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public class AdminTokenResponse
{
    public string AccessToken { get; set; } = "";
    public long ExpiresIn { get; set; }
}

public class AdminMe
{
    public string Username { get; set; } = "";
    public string Role { get; set; } = "";
    public string RoleName { get; set; } = "";
}

public class AdminBooking
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Service { get; set; }
    public string Message { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class AdminFeedback
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public int Rating { get; set; }
    public string Message { get; set; } = "";
    public string? PageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminDashboard
{
    public int TotalBookings { get; set; }
    public int NewBookings { get; set; }
    public int TotalFeedback { get; set; }
    public decimal AvgRating { get; set; }
    public int ServiceCount { get; set; }
    public int CityCount { get; set; }
    public List<AdminBooking> RecentBookings { get; set; } = new();
}

public class AdminBookingsResponse
{
    public List<string> Statuses { get; set; } = new();
    public List<AdminBooking> Bookings { get; set; } = new();
}

public class AdminFeedbackResponse
{
    public int Count { get; set; }
    public decimal AvgRating { get; set; }
    public List<AdminFeedback> Feedback { get; set; } = new();
}

public class AdminStatusRequest
{
    public string Status { get; set; } = "";
}
