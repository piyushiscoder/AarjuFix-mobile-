using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.ViewModels;

namespace AarjuFix.Mobile.Pages;

public partial class SearchPage : ContentPage
{
    private readonly SearchViewModel _vm;

    public SearchPage(SearchViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Attach();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _vm.Detach();
    }

    private void OnServiceTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: ServiceSummary service })
            _vm.OpenServiceCommand.Execute(service);
    }
}
