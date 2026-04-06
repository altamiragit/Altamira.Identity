using Altamira.Identity.Maui.ViewModels;

namespace Altamira.Identity.Maui.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
