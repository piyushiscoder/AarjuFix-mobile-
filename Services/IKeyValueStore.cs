namespace AarjuFix.Mobile.Services;

// Small storage abstraction so the cart and app state can be saved on the phone
// (MauiPreferencesStore) and still be tested without MAUI.
public interface IKeyValueStore
{
    string? Get(string key);
    void Set(string key, string value);
}
