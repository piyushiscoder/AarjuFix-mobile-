namespace AarjuFix.Mobile.Services;

public enum ThemeChoice
{
    System,
    Light,
    Dark
}

// Light / dark theme. The choice is saved on the phone; "System" follows the phone's own setting.
// Pages read colours with {DynamicResource Key}, so replacing the values here repaints the whole app.
public class ThemeService
{
    private const string StoreKey = "app.theme";

    // Key, light value, dark value
    private static readonly (string Key, string Light, string Dark)[] Palette =
    {
        ("Primary",     "#F04E5E", "#F25A69"),
        ("PrimaryDark", "#D63A4A", "#FF8A95"),
        ("PrimarySoft", "#FDECEE", "#3A2227"),
        ("PageBg",      "#F5F6F8", "#0F1115"),
        ("Surface",     "#FFFFFF", "#1A1D23"),
        ("SurfaceAlt",  "#F0F1F4", "#23272F"),
        ("TextMain",    "#1D1D1F", "#F2F3F5"),
        ("Muted",       "#6B6F76", "#9AA0A8"),
        ("Line",        "#EBEDF0", "#2A2E36"),
        ("Star",        "#F5A623", "#F7B748"),
        ("Ok",          "#1A9C5A", "#3DD68C"),
        ("Danger",      "#C62828", "#FF6B6B"),
        ("BarBg",       "#1D1D1F", "#2A2E36"),
        ("HeroStart",   "#F04E5E", "#B83140"),
        ("HeroEnd",     "#FF8A5B", "#C0563A"),
        ("TabBarBg",    "#FFFFFF", "#15181D"),
    };

    private readonly IKeyValueStore _store;
    private Application? _app;

    public ThemeService(IKeyValueStore store)
    {
        _store = store;
        Choice = Enum.TryParse<ThemeChoice>(store.Get(StoreKey), out var saved) ? saved : ThemeChoice.System;
    }

    public ThemeChoice Choice { get; private set; }

    public event EventHandler? Changed;

    // Called once by App when the app starts
    public void Start(Application app)
    {
        if (_app != null)
            return;

        _app = app;
        app.RequestedThemeChanged += (_, _) => ApplyColours(app);
        Apply();
    }

    public void Set(ThemeChoice choice)
    {
        if (choice == Choice)
            return;

        Choice = choice;
        _store.Set(StoreKey, choice.ToString());
        Apply();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void Apply()
    {
        if (_app is not { } app)
            return;

        // Also switches native parts (pickers, keyboard, dialogs) to the same theme
        app.UserAppTheme = Choice switch
        {
            ThemeChoice.Light => AppTheme.Light,
            ThemeChoice.Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };
        ApplyColours(app);
    }

    private static void ApplyColours(Application app)
    {
        var dark = app.RequestedTheme == AppTheme.Dark;
        foreach (var (key, light, darkValue) in Palette)
            app.Resources[key] = Color.FromArgb(dark ? darkValue : light);
    }
}
