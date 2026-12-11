using AarjuFix.Mobile.ViewModels;

namespace AarjuFix.Mobile.Pages;

public partial class FeedbackPage : ContentPage
{
    private readonly FeedbackViewModel _vm;

    public FeedbackPage(FeedbackViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Prefill();
    }
}
