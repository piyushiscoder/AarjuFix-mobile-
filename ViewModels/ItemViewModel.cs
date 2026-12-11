using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AarjuFix.Mobile.ViewModels;

// One bookable service item (e.g. "Tap Repair") with its Add / − qty + controls.
public partial class ItemViewModel : ObservableObject
{
    private readonly CartService _cart;
    private readonly string _pageName;

    public ItemViewModel(ServiceItem item, string pageName, CartService cart)
    {
        Item = item;
        _pageName = pageName;
        _cart = cart;
        Qty = cart.GetQty(item.Id);
    }

    public ServiceItem Item { get; }

    public int Id => Item.Id;
    public string Name => Item.Name;
    public string Icon => string.IsNullOrEmpty(Item.Icon) ? "🛠️" : Item.Icon;
    public string? Tag => Item.Tag;
    public bool HasTag => !string.IsNullOrEmpty(Item.Tag);

    public string RatingText => string.IsNullOrEmpty(Item.ReviewCount)
        ? $"★ {Item.Rating:0.0#}"
        : $"★ {Item.Rating:0.0#}  ({Item.ReviewCount})";

    public string PriceText => (Item.OptionsCount > 1 ? "Starts at " : "") + Format.Rupee(Item.Price);
    public bool HasDiscount => Item.DiscountPercent > 0 && Item.Mrp.HasValue;
    public string MrpText => Item.Mrp.HasValue ? Format.Rupee(Item.Mrp.Value) : "";
    public string OffText => $"{Item.DiscountPercent}% off";

    public string DescriptionText => string.Join("\n", Item.DescriptionList.Select(d => "• " + d));
    public bool HasDescription => Item.DescriptionList.Count > 0;

    public string OptionsText => $"{Item.OptionsCount} options";
    public bool HasOptions => Item.OptionsCount > 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(InCart))]
    [NotifyPropertyChangedFor(nameof(NotInCart))]
    private int qty;

    public bool InCart => Qty > 0;
    public bool NotInCart => Qty == 0;

    [RelayCommand]
    private void Add() => _cart.Add(Item.Id, Item.Name, Item.Price, _pageName);

    [RelayCommand]
    private void Increment() => _cart.Increment(Item.Id);

    [RelayCommand]
    private void Decrement() => _cart.Decrement(Item.Id);
}

// A category heading (e.g. "Toilet") and its items, for the grouped list.
public class CategoryGroup : List<ItemViewModel>
{
    public CategoryGroup(ServiceCategory category, IEnumerable<ItemViewModel> items) : base(items)
    {
        Title = $"{category.Icon} {category.Name}".Trim();
    }

    public string Title { get; }
}
