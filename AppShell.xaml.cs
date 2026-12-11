using AarjuFix.Mobile.Pages;
using AarjuFix.Mobile.Services;

namespace AarjuFix.Mobile;

public partial class AppShell : Shell
{
    private readonly CartService _cart;

    public AppShell(CartService cart)
    {
        InitializeComponent();

        // Opened with: Shell.Current.GoToAsync("service", new Dictionary<string, object> { ["slug"] = "plumbing" })
        Routing.RegisterRoute(Routes.Service, typeof(ServiceDetailPage));

        // Admin screens, opened from the "More" tab
        Routing.RegisterRoute(Routes.AdminLogin, typeof(AdminLoginPage));
        Routing.RegisterRoute(Routes.AdminDashboard, typeof(AdminDashboardPage));
        Routing.RegisterRoute(Routes.AdminBookings, typeof(AdminBookingsPage));
        Routing.RegisterRoute(Routes.AdminFeedback, typeof(AdminFeedbackPage));

        _cart = cart;
        _cart.Changed += (_, _) => UpdateCartTitle();
        UpdateCartTitle();
    }

    private void UpdateCartTitle() =>
        CartTab.Title = _cart.Count > 0 ? $"Cart ({_cart.Count})" : "Cart";
}
