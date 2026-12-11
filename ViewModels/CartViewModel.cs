using System.Collections.ObjectModel;
using System.Net.Mail;
using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AarjuFix.Mobile.ViewModels;

public class CartLineViewModel
{
    public CartLineViewModel(CartLine line, CartService cart)
    {
        Name = line.Name;
        PageName = line.PageName;
        Qty = line.Qty;
        LineTotalText = Format.Rupee(line.LineTotal);
        IncrementCommand = new RelayCommand(() => cart.Increment(line.ItemId));
        DecrementCommand = new RelayCommand(() => cart.Decrement(line.ItemId));
    }

    public string Name { get; }
    public string PageName { get; }
    public int Qty { get; }
    public string LineTotalText { get; }
    public IRelayCommand IncrementCommand { get; }
    public IRelayCommand DecrementCommand { get; }
}

public partial class CartViewModel : ObservableObject
{
    private readonly ApiClient _api;
    private readonly AppState _state;
    private readonly CartService _cart;

    public CartViewModel(ApiClient api, AppState state, CartService cart)
    {
        _api = api;
        _state = state;
        _cart = cart;
    }

    public ObservableCollection<CartLineViewModel> Lines { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasItems))]
    private bool isEmpty = true;

    public bool HasItems => !IsEmpty;

    [ObservableProperty]
    private string totalText = "";

    [ObservableProperty]
    private string cityText = "";

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string phone = "";

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string address = "";

    [ObservableProperty]
    private string note = "";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? error;

    public bool HasError => Error != null;

    public void Attach()
    {
        _cart.Changed += OnCartChanged;
        Refresh();

        CityText = string.IsNullOrEmpty(_state.CityName)
            ? "City: not selected (choose it on the Home tab)"
            : $"City: {_state.CityName}";

        // Fill in details saved from the last booking
        if (Name.Length == 0) Name = _state.CustomerName;
        if (Phone.Length == 0) Phone = _state.CustomerPhone;
        if (Email.Length == 0) Email = _state.CustomerEmail;
        if (Address.Length == 0) Address = _state.CustomerAddress;
    }

    public void Detach() => _cart.Changed -= OnCartChanged;

    private void OnCartChanged(object? sender, EventArgs e) => Refresh();

    private void Refresh()
    {
        Lines.ReplaceWith(_cart.Lines.Select(l => new CartLineViewModel(l, _cart)));
        IsEmpty = Lines.Count == 0;
        TotalText = Format.Rupee(_cart.Total);
    }

    [RelayCommand]
    private void ClearCart() => _cart.Clear();

    [RelayCommand]
    private Task BrowseServices() => Shell.Current.GoToAsync("//home");

    [RelayCommand]
    private async Task BookAsync()
    {
        Error = Validate();
        if (Error != null)
            return;

        IsBusy = true;
        var result = await _api.BookAsync(new BookingRequest
        {
            Name = Name.Trim(),
            Phone = Phone.Trim(),
            Email = Email.Trim(),
            CitySlug = _state.CitySlug!,
            Address = Address.Trim(),
            Note = Note.Trim(),
            Items = _cart.ToBookingLines()
        });
        IsBusy = false;

        if (!result.Ok)
        {
            Error = result.Error;
            return;
        }

        _state.CustomerName = Name.Trim();
        _state.CustomerPhone = Phone.Trim();
        _state.CustomerEmail = Email.Trim();
        _state.CustomerAddress = Address.Trim();

        _cart.Clear();
        Note = "";

        var booking = result.Value!;
        await Shell.Current.DisplayAlertAsync(
            "Booking sent",
            $"{booking.Message}\n\nBooking no. #{booking.BookingId}\nTotal: {Format.Rupee(booking.Total)}",
            "OK");
    }

    // Quick checks before calling the server; the server checks everything again
    private string? Validate()
    {
        if (string.IsNullOrEmpty(_state.CitySlug))
            return "Please choose your city on the Home tab.";
        if (_cart.Count == 0)
            return "Your cart is empty.";
        if (string.IsNullOrWhiteSpace(Name))
            return "Please enter your name.";

        var digits = Phone.Count(char.IsDigit);
        if (digits < 10 || Phone.Trim().Length > 20)
            return "Please enter a valid phone number.";

        if (!MailAddress.TryCreate(Email.Trim(), out _))
            return "Please enter a valid email address.";

        return null;
    }
}
