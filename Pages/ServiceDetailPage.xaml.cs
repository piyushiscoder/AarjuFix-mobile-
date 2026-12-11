using AarjuFix.Mobile.ViewModels;

namespace AarjuFix.Mobile.Pages;

// Shell passes the "slug" query parameter to the view model (IQueryAttributable).
public partial class ServiceDetailPage : ContentPage
{
    private readonly ServiceDetailViewModel _vm;

    public ServiceDetailPage(ServiceDetailViewModel vm)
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
}
