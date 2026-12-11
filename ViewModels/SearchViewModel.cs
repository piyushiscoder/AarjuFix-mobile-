using System.Collections.ObjectModel;
using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AarjuFix.Mobile.ViewModels;

public partial class SearchItemViewModel : ObservableObject
{
    private readonly SearchItemResult _item;
    private readonly CartService _cart;

    public SearchItemViewModel(SearchItemResult item, CartService cart)
    {
        _item = item;
        _cart = cart;
        Qty = cart.GetQty(item.Id);
    }

    public string Name => _item.Name;
    public string Subtitle => $"{_item.PageName} › {_item.CategoryName}";
    public string PriceText => Format.Rupee(_item.Price);
    public string RatingText => $"★ {_item.Rating:0.0#}";
    public string PageSlug => _item.PageSlug;
    public int Id => _item.Id;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AddText))]
    private int qty;

    public string AddText => Qty > 0 ? $"Added ({Qty})" : "Add";

    [RelayCommand]
    private void Add() => _cart.Add(_item.Id, _item.Name, _item.Price, _item.PageName);

    [RelayCommand]
    private Task Open() =>
        Shell.Current.GoToAsync("service", new Dictionary<string, object> { ["slug"] = _item.PageSlug });
}

public partial class SearchViewModel : ObservableObject
{
    private const string Hint = "Type at least 2 letters, e.g. 'tap', 'leak' or 'AC'.";

    private readonly ApiClient _api;
    private readonly CartService _cart;
    private CancellationTokenSource? _cts;

    public SearchViewModel(ApiClient api, CartService cart)
    {
        _api = api;
        _cart = cart;
    }

    public ObservableCollection<ServiceSummary> Services { get; } = new();
    public ObservableCollection<SearchItemViewModel> Items { get; } = new();

    [ObservableProperty]
    private string query = "";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMessage))]
    private string? message = Hint;

    public bool HasMessage => Message != null;

    [ObservableProperty]
    private bool hasServices;

    [ObservableProperty]
    private bool hasItems;

    public void Attach() => _cart.Changed += OnCartChanged;

    public void Detach() => _cart.Changed -= OnCartChanged;

    private void OnCartChanged(object? sender, EventArgs e)
    {
        foreach (var item in Items)
            item.Qty = _cart.GetQty(item.Id);
    }

    // Search as the user types, after a short pause
    partial void OnQueryChanged(string value) => _ = RunSearchAsync(value, debounce: true);

    [RelayCommand]
    private Task Search() => RunSearchAsync(Query, debounce: false);

    [RelayCommand]
    private Task OpenService(ServiceSummary service) =>
        Shell.Current.GoToAsync("service", new Dictionary<string, object> { ["slug"] = service.Slug });

    private async Task RunSearchAsync(string text, bool debounce)
    {
        _cts?.Cancel();
        var cts = _cts = new CancellationTokenSource();

        if (debounce)
        {
            try { await Task.Delay(350, cts.Token); }
            catch (TaskCanceledException) { return; }
        }

        text = text.Trim();
        if (text.Length < 2)
        {
            IsBusy = false;
            Show(new List<ServiceSummary>(), new List<SearchItemResult>());
            Message = Hint;
            return;
        }

        IsBusy = true;
        var result = await _api.SearchAsync(text, cts.Token);
        if (cts.IsCancellationRequested)
            return; // a newer search has started
        IsBusy = false;

        if (!result.Ok)
        {
            Show(new List<ServiceSummary>(), new List<SearchItemResult>());
            Message = result.Error;
            return;
        }

        Show(result.Value!.Services, result.Value.Items);
        Message = HasServices || HasItems ? null : $"No services found for '{text}'.";
    }

    private void Show(List<ServiceSummary> services, List<SearchItemResult> items)
    {
        Services.ReplaceWith(services);
        Items.ReplaceWith(items.Select(i => new SearchItemViewModel(i, _cart)));
        HasServices = Services.Count > 0;
        HasItems = Items.Count > 0;
    }
}
