using AarjuFix.Mobile.Pages;
using AarjuFix.Mobile.Services;
using AarjuFix.Mobile.ViewModels;

namespace AarjuFix.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Services shared by the whole app
        builder.Services.AddSingleton<IKeyValueStore, MauiPreferencesStore>();
        builder.Services.AddSingleton(_ => new HttpClient
        {
            BaseAddress = new Uri(AppConfig.BaseUrl),
            Timeout = TimeSpan.FromSeconds(20)
        });
        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<CartService>();
        builder.Services.AddSingleton<AppState>();
        builder.Services.AddSingleton<ThemeService>();
        builder.Services.AddSingleton<ISecretStore, MauiSecretStore>();
        builder.Services.AddSingleton<AdminSession>();
        builder.Services.AddSingleton<AppShell>();

        // Tab pages live for the whole session
        builder.Services.AddSingleton<HomeViewModel>();
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<SearchViewModel>();
        builder.Services.AddSingleton<SearchPage>();
        builder.Services.AddSingleton<CartViewModel>();
        builder.Services.AddSingleton<CartPage>();
        builder.Services.AddSingleton<FeedbackViewModel>();
        builder.Services.AddSingleton<FeedbackPage>();
        builder.Services.AddSingleton<MoreViewModel>();
        builder.Services.AddSingleton<MorePage>();

        // A new page every time one is opened
        builder.Services.AddTransient<ServiceDetailViewModel>();
        builder.Services.AddTransient<ServiceDetailPage>();
        builder.Services.AddTransient<AdminLoginViewModel>();
        builder.Services.AddTransient<AdminLoginPage>();
        builder.Services.AddTransient<AdminDashboardViewModel>();
        builder.Services.AddTransient<AdminDashboardPage>();
        builder.Services.AddTransient<AdminBookingsViewModel>();
        builder.Services.AddTransient<AdminBookingsPage>();
        builder.Services.AddTransient<AdminFeedbackViewModel>();
        builder.Services.AddTransient<AdminFeedbackPage>();

        return builder.Build();
    }
}
