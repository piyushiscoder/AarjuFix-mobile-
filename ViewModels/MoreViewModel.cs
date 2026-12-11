using AarjuFix.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AarjuFix.Mobile.ViewModels;

// The "More" tab: theme, admin login and about the app.
public partial class MoreViewModel : ObservableObject
{
    public const string DeveloperName = "Piyush";

    private readonly ThemeService _theme;
    private readonly AdminSession _session;
    private readonly AppState _state;

    public MoreViewModel(ThemeService theme, AdminSession session, AppState state)
    {
        _theme = theme;
        _session = session;
        _state = state;
        _theme.Changed += (_, _) => RefreshTheme();
        _session.Changed += (_, _) => RefreshAdmin();
    }

    // ---------- Theme ----------

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotSystemTheme))]
    private bool isSystemTheme;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotLightTheme))]
    private bool isLightTheme;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotDarkTheme))]
    private bool isDarkTheme;

    public bool IsNotSystemTheme => !IsSystemTheme;
    public bool IsNotLightTheme => !IsLightTheme;
    public bool IsNotDarkTheme => !IsDarkTheme;

    [RelayCommand]
    private void SetTheme(string choice)
    {
        if (Enum.TryParse<ThemeChoice>(choice, out var value))
            _theme.Set(value);
    }

    // ---------- Admin ----------

    [ObservableProperty]
    private bool isAdminLoggedIn;

    [ObservableProperty]
    private string adminText = "";

    [RelayCommand]
    private Task OpenAdmin() =>
        Shell.Current.GoToAsync(_session.IsLoggedIn ? Routes.AdminDashboard : Routes.AdminLogin);

    [RelayCommand]
    private async Task Logout()
    {
        if (await Shell.Current.DisplayAlertAsync("Log out", "Log out of the admin account on this phone?", "Log out", "Cancel"))
            _session.SignOut();
    }

    // ---------- About ----------

    public string AppName => _state.Settings.BrandName;
    public string VersionText => $"Version {AppInfo.Current.VersionString} ({AppInfo.Current.BuildString})";
    public string DeveloperText => $"Developed by {DeveloperName}";
    public string? Phone => _state.Settings.Phone;
    public string? Email => _state.Settings.Email;
    public bool HasPhone => !string.IsNullOrWhiteSpace(Phone);
    public bool HasEmail => !string.IsNullOrWhiteSpace(Email);

    [RelayCommand]
    private void CallUs()
    {
        if (HasPhone && PhoneDialer.Default.IsSupported)
            PhoneDialer.Default.Open(Phone!);
    }

    [RelayCommand]
    private async Task EmailUs()
    {
        if (HasEmail)
            await Launcher.Default.OpenAsync($"mailto:{Email}");
    }

    // Called by the page each time it is shown
    public async Task RefreshAsync()
    {
        await _session.LoadAsync();
        RefreshTheme();
        RefreshAdmin();
        OnPropertyChanged(nameof(AppName));
        OnPropertyChanged(nameof(Phone));
        OnPropertyChanged(nameof(Email));
        OnPropertyChanged(nameof(HasPhone));
        OnPropertyChanged(nameof(HasEmail));
    }

    private void RefreshTheme()
    {
        IsSystemTheme = _theme.Choice == ThemeChoice.System;
        IsLightTheme = _theme.Choice == ThemeChoice.Light;
        IsDarkTheme = _theme.Choice == ThemeChoice.Dark;
    }

    private void RefreshAdmin()
    {
        IsAdminLoggedIn = _session.IsLoggedIn;
        AdminText = _session.IsLoggedIn
            ? $"Logged in as {_session.Username} ({_session.RoleName})"
            : "For the owner and staff: see bookings and feedback.";
    }
}
