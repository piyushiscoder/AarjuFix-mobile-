using System.Collections.ObjectModel;
using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AarjuFix.Mobile.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly ApiClient _api;
    private readonly AppState _state;
    private bool _loaded;
    private bool _applyingCity;

    public HomeViewModel(ApiClient api, AppState state)
    {
        _api = api;
        _state = state;
    }

    public ObservableCollection<City> Cities { get; } = new();
    public ObservableCollection<ServiceSummary> Services { get; } = new();
    public ObservableCollection<string> Promise { get; } = new();

    [ObservableProperty]
    private string brandName = "AarjuFix";

    [ObservableProperty]
    private string? tagline;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhone))]
    private string? phone;

    public bool HasPhone => !string.IsNullOrWhiteSpace(Phone);

    [ObservableProperty]
    private bool hasPromise;

    [ObservableProperty]
    private City? selectedCity;

    // IsBusy = the spinner for the first load and "Try again";
    // IsRefreshing = the pull-to-refresh spinner, which shows its own indicator.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowSpinner))]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowSpinner))]
    private bool isRefreshing;

    public bool ShowSpinner => IsBusy && !IsRefreshing;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? error;

    public bool HasError => Error != null;

    public async Task EnsureLoadedAsync()
    {
        if (!_loaded)
            await LoadAsync();
    }

    partial void OnSelectedCityChanged(City? value)
    {
        if (value != null && !_applyingCity)
            _state.SetCity(value);
    }

    [RelayCommand]
    private async Task Refresh()
    {
        await LoadAsync();
        IsRefreshing = false;
    }

    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Error = null;

        var result = await _api.GetHomeAsync(_state.CitySlug);
        IsBusy = false;

        if (!result.Ok)
        {
            Error = result.Error;
            return;
        }

        var data = result.Value!;
        _state.Settings = data.Settings;
        BrandName = data.Settings.BrandName;
        Tagline = data.Settings.Tagline;
        Phone = data.Settings.Phone;

        Services.ReplaceWith(data.Services);
        Promise.ReplaceWith(data.Settings.PromiseList);
        HasPromise = Promise.Count > 0;

        _applyingCity = true;
        Cities.ReplaceWith(data.Cities);
        SelectedCity = Cities.FirstOrDefault(c => c.Slug == data.SelectedCity?.Slug);
        _applyingCity = false;

        // First launch: remember the default city the server picked
        if (SelectedCity != null)
            _state.SetCity(SelectedCity);

        _loaded = true;
    }

    [RelayCommand]
    private Task OpenService(ServiceSummary service) =>
        Shell.Current.GoToAsync("service", new Dictionary<string, object> { ["slug"] = service.Slug });

    [RelayCommand]
    private Task OpenSearch() => Shell.Current.GoToAsync("//search");

    [RelayCommand]
    private void CallUs()
    {
        try
        {
            if (HasPhone && PhoneDialer.Default.IsSupported)
                PhoneDialer.Default.Open(Phone!);
        }
        catch (Exception)
        {
            // No dialer on this device (e.g. a tablet); nothing else to do
        }
    }
}
