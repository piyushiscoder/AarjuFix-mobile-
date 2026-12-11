using System.Collections.ObjectModel;
using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AarjuFix.Mobile.ViewModels;

public partial class ServiceDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly ApiClient _api;
    private readonly AppState _state;
    private readonly CartService _cart;
    private string _slug = "";

    public ServiceDetailViewModel(ApiClient api, AppState state, CartService cart)
    {
        _api = api;
        _state = state;
        _cart = cart;
    }

    public ObservableCollection<CategoryGroup> Groups { get; } = new();
    public ObservableCollection<string> TrustBadges { get; } = new();
    public ObservableCollection<Faq> Faqs { get; } = new();
    public ObservableCollection<string> Promise { get; } = new();

    [ObservableProperty]
    private string pageName = "";

    [ObservableProperty]
    private string title = "";

    [ObservableProperty]
    private string ratingText = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasBanner))]
    private string? bannerTitle;

    [ObservableProperty]
    private string? bannerSubtitle;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasBannerCode))]
    private string? bannerCode;

    public bool HasBanner => !string.IsNullOrEmpty(BannerTitle);
    public bool HasBannerCode => !string.IsNullOrEmpty(BannerCode);
    public string BannerCodeText => $"Use code: {BannerCode}";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAreas))]
    private string areasText = "";

    public bool HasAreas => AreasText.Length > 0;

    [ObservableProperty]
    private string areasTitle = "";

    [ObservableProperty]
    private bool hasFaqs;

    [ObservableProperty]
    private bool hasPromise;

    [ObservableProperty]
    private string promiseTitle = "";

    [ObservableProperty]
    private bool isEmpty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? error;

    public bool HasError => Error != null;

    [ObservableProperty]
    private bool hasCart;

    [ObservableProperty]
    private string cartSummary = "";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("slug", out var value) && value is string slug && slug != _slug)
        {
            _slug = slug;
            LoadCommand.Execute(null);
        }
    }

    // Called by the page so the qty controls follow the cart while the page is visible
    public void Attach()
    {
        _cart.Changed += OnCartChanged;
        RefreshCart();
    }

    public void Detach() => _cart.Changed -= OnCartChanged;

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Error = null;

        var result = await _api.GetServiceAsync(_slug, _state.CitySlug);
        IsBusy = false;

        if (!result.Ok)
        {
            Error = result.Error;
            return;
        }

        var data = result.Value!;
        var page = data.Page;

        PageName = page.Name;
        Title = page.Title;
        RatingText = $"★ {page.Rating:0.00}  ({page.RatingCount} ratings)";
        BannerTitle = page.BannerTitle;
        BannerSubtitle = page.BannerSubtitle;
        BannerCode = page.BannerCode;
        OnPropertyChanged(nameof(BannerCodeText));

        TrustBadges.ReplaceWith(page.TrustBadgeList.Select(b => "✓ " + b));

        Groups.ReplaceWith(data.Categories
            .Where(c => c.Items.Count > 0)
            .Select(c => new CategoryGroup(c, c.Items.Select(i => new ItemViewModel(i, page.Name, _cart)))));
        IsEmpty = Groups.Count == 0;

        Faqs.ReplaceWith(data.Faqs);
        HasFaqs = Faqs.Count > 0;

        PromiseTitle = $"The {_state.Settings.BrandName} promise";
        Promise.ReplaceWith(data.Promise.Select(p => "✓ " + p));
        HasPromise = Promise.Count > 0;

        AreasTitle = $"Service areas in {data.City.Name}";
        AreasText = string.Join(" · ", data.Areas.Select(a => a.Name));

        RefreshCart();
    }

    [RelayCommand]
    private Task OpenCart() => Shell.Current.GoToAsync("//cart");

    private void OnCartChanged(object? sender, EventArgs e) => RefreshCart();

    private void RefreshCart()
    {
        foreach (var group in Groups)
            foreach (var item in group)
                item.Qty = _cart.GetQty(item.Id);

        HasCart = _cart.Count > 0;
        CartSummary = $"{_cart.Count} item{(_cart.Count == 1 ? "" : "s")} · {Format.Rupee(_cart.Total)}";
    }
}
