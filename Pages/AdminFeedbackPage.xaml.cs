using AarjuFix.Mobile.ViewModels;

namespace AarjuFix.Mobile.Pages;

public partial class AdminFeedbackPage : ContentPage
{
    private readonly AdminFeedbackViewModel _vm;

    public AdminFeedbackPage(AdminFeedbackViewModel vm)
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
