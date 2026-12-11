using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.ViewModels;

namespace AarjuFix.Mobile.Pages;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _vm;

    public HomePage(HomeViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.EnsureLoadedAsync();
    }

    private void OnServiceTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: ServiceSummary service })
            _vm.OpenServiceCommand.Execute(service);
    }
}
