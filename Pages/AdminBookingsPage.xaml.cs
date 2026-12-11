using AarjuFix.Mobile.ViewModels;

namespace AarjuFix.Mobile.Pages;

// Shell passes the "status" filter to the view model (IQueryAttributable).
public partial class AdminBookingsPage : ContentPage
{
    private readonly AdminBookingsViewModel _vm;

    public AdminBookingsPage(AdminBookingsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.EnsureLoadedAsync();
    }
}
