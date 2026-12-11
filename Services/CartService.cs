using System.Text.Json;
using AarjuFix.Mobile.Models;

namespace AarjuFix.Mobile.Services;

public class CartLine
{
    public int ItemId { get; set; }
    public string Name { get; set; } = "";
    public string PageName { get; set; } = "";
    public int Price { get; set; }
    public int Qty { get; set; }

    public int LineTotal => Price * Qty;
}

// The cart, saved on the phone so it survives closing the app.
// Prices here are for display only; the server recalculates the total from its own prices.
public class CartService
{
    public const int MaxQty = 20;
    private const string StoreKey = "cart";

    private readonly IKeyValueStore _store;
    private readonly List<CartLine> _lines;

    public event EventHandler? Changed;

    public CartService(IKeyValueStore store)
    {
        _store = store;
        _lines = Load();
    }

    public IReadOnlyList<CartLine> Lines => _lines;
    public int Count => _lines.Sum(l => l.Qty);
    public int Total => _lines.Sum(l => l.LineTotal);

    public int GetQty(int itemId) => _lines.FirstOrDefault(l => l.ItemId == itemId)?.Qty ?? 0;

    public void Add(int itemId, string name, int price, string pageName)
    {
        var line = _lines.FirstOrDefault(l => l.ItemId == itemId);
        if (line == null)
        {
            _lines.Add(new CartLine { ItemId = itemId, Name = name, Price = price, PageName = pageName, Qty = 1 });
        }
        else
        {
            if (line.Qty >= MaxQty)
                return;
            line.Qty++;
        }
        SaveAndNotify();
    }

    public void Increment(int itemId)
    {
        var line = _lines.FirstOrDefault(l => l.ItemId == itemId);
        if (line == null || line.Qty >= MaxQty)
            return;
        line.Qty++;
        SaveAndNotify();
    }

    public void Decrement(int itemId)
    {
        var line = _lines.FirstOrDefault(l => l.ItemId == itemId);
        if (line == null)
            return;
        line.Qty--;
        if (line.Qty <= 0)
            _lines.Remove(line);
        SaveAndNotify();
    }

    public void Clear()
    {
        _lines.Clear();
        SaveAndNotify();
    }

    public List<BookingLine> ToBookingLines() =>
        _lines.Select(l => new BookingLine { ItemId = l.ItemId, Qty = l.Qty }).ToList();

    private List<CartLine> Load()
    {
        try
        {
            var json = _store.Get(StoreKey);
            return string.IsNullOrEmpty(json)
                ? new List<CartLine>()
                : JsonSerializer.Deserialize<List<CartLine>>(json) ?? new List<CartLine>();
        }
        catch (JsonException)
        {
            return new List<CartLine>();
        }
    }

    private void SaveAndNotify()
    {
        _store.Set(StoreKey, JsonSerializer.Serialize(_lines));
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
