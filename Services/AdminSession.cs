namespace AarjuFix.Mobile.Services;

// Keeps a secret (the admin login token) in the phone's encrypted storage.
public interface ISecretStore
{
    Task<string?> GetAsync(string key);
    Task SetAsync(string key, string value);
    void Remove(string key);
}

public class MauiSecretStore : ISecretStore
{
    public async Task<string?> GetAsync(string key)
    {
        try
        {
            return await SecureStorage.Default.GetAsync(key);
        }
        catch (Exception)
        {
            // The encrypted store can become unreadable (e.g. after a restore); then the admin just logs in again
            SecureStorage.Default.Remove(key);
            return null;
        }
    }

    public async Task SetAsync(string key, string value)
    {
        try
        {
            await SecureStorage.Default.SetAsync(key, value);
        }
        catch (Exception)
        {
            // Not saved (e.g. iOS keychain unavailable in a sideloaded test build): the login still
            // works until the app is closed, then the admin logs in again
        }
    }

    public void Remove(string key)
    {
        try
        {
            SecureStorage.Default.Remove(key);
        }
        catch (Exception)
        {
            // Nothing stored or store unavailable: nothing to remove
        }
    }
}

// The admin who is logged in on this phone, if any. The login stays until Logout or until the token expires (30 days).
public class AdminSession
{
    private const string TokenKey = "admin.token";

    private readonly ISecretStore _secrets;
    private readonly IKeyValueStore _store;
    private bool _loaded;

    public AdminSession(ISecretStore secrets, IKeyValueStore store)
    {
        _secrets = secrets;
        _store = store;
    }

    public event EventHandler? Changed;

    public string? Token { get; private set; }
    public bool IsLoggedIn => Token != null;
    public string Username => _store.Get("admin.username") ?? "";
    public string RoleName => _store.Get("admin.role") ?? "";

    public async Task LoadAsync()
    {
        if (_loaded)
            return;

        _loaded = true;
        Token = await _secrets.GetAsync(TokenKey);
    }

    public async Task SignInAsync(string token, string username, string roleName)
    {
        await _secrets.SetAsync(TokenKey, token);
        _store.Set("admin.username", username);
        _store.Set("admin.role", roleName);
        Token = token;
        _loaded = true;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void SignOut()
    {
        _secrets.Remove(TokenKey);
        _store.Set("admin.username", "");
        _store.Set("admin.role", "");
        Token = null;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
