using AarjuFix.Mobile.ViewModels;

namespace AarjuFix.Mobile.Pages;

public partial class AdminLoginPage : ContentPage
{
    public AdminLoginPage(AdminLoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
