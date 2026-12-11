using System.Reflection;

namespace AarjuFix.Mobile;

public static class AppConfig
{
    // A build can point at any server without editing code, e.g. to test on a real phone:
    //   dotnet publish -f net10.0-android -c Release -p:ApiBaseUrl=http://172.16.10.45:5284/
    // (that IP must also be listed in Platforms/Android/Resources/xml/network_security_config.xml).
    private static readonly string? BuildUrl = typeof(AppConfig).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .FirstOrDefault(a => a.Key == "ApiBaseUrl" && !string.IsNullOrWhiteSpace(a.Value))?.Value;

#if DEBUG
    // Development: the website running on your PC with the "http" profile (port 5284).
    // The Android emulator sees your PC as 10.0.2.2; the iOS simulator can use localhost.
    public static string BaseUrl => BuildUrl ??
        (DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5284/" : "http://localhost:5284/");
#else
    // TODO: set this to the live website address (must be https) before publishing the app.
    public static string BaseUrl => BuildUrl ?? "https://www.aarjufix.com/";
#endif
}
