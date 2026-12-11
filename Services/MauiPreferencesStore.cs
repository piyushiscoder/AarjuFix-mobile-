namespace AarjuFix.Mobile.Services;

// Saves values on the phone using MAUI Preferences.
public class MauiPreferencesStore : IKeyValueStore
{
    public string? Get(string key) => Preferences.Default.Get<string?>(key, null);

    public void Set(string key, string value) => Preferences.Default.Set(key, value);
}
