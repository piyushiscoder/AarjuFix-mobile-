using AarjuFix.Mobile.Models;

namespace AarjuFix.Mobile.Services;

// Things the whole app shares: the chosen city, the site settings and the customer's saved details.
public class AppState
{
    private readonly IKeyValueStore _store;

    public event EventHandler? CityChanged;

    public AppState(IKeyValueStore store)
    {
        _store = store;
        CitySlug = store.Get("city.slug");
        CityName = store.Get("city.name") ?? "";
    }

    public string? CitySlug { get; private set; }
    public string CityName { get; private set; }
    public SiteSettings Settings { get; set; } = new();

    public void SetCity(City city)
    {
        if (city.Slug == CitySlug)
            return;

        CitySlug = city.Slug;
        CityName = city.Name;
        _store.Set("city.slug", city.Slug);
        _store.Set("city.name", city.Name);
        CityChanged?.Invoke(this, EventArgs.Empty);
    }

    // Remembered so the customer does not retype them for every booking
    public string CustomerName { get => _store.Get("customer.name") ?? ""; set => _store.Set("customer.name", value); }
    public string CustomerPhone { get => _store.Get("customer.phone") ?? ""; set => _store.Set("customer.phone", value); }
    public string CustomerEmail { get => _store.Get("customer.email") ?? ""; set => _store.Set("customer.email", value); }
    public string CustomerAddress { get => _store.Get("customer.address") ?? ""; set => _store.Set("customer.address", value); }
}
