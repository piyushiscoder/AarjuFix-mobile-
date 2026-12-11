using AarjuFix.Mobile.Services;

namespace AarjuFix.Mobile;

public partial class App : Application
{
    private readonly AppShell _shell;

    public App(AppShell shell, ThemeService theme)
    {
        InitializeComponent();
        _shell = shell;

        // Light, dark or the phone's setting, as chosen on the "More" tab
        theme.Start(this);
    }

    protected override Window CreateWindow(IActivationState? activationState) => new Window(_shell);
}
