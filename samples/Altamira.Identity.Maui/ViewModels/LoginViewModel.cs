using Altamira.Identity.Application.DTOs;
using Altamira.Identity.Maui.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Altamira.Identity.Maui.ViewModels;

public partial class LoginViewModel(AuthService auth, IdentityApiService api) : ObservableObject
{
    [ObservableProperty]
    private bool _isLoggedIn;

    [ObservableProperty]
    private string _userDisplayName = "";

    [ObservableProperty]
    private string _tenantName = "";

    [ObservableProperty]
    private string _roles = "";

    [ObservableProperty]
    private string? _errorMessage;

    [RelayCommand]
    private async Task LoginAsync()
    {
        try
        {
            ErrorMessage = null;
            var result = await auth.SignInAsync();
            var user = await api.ProvisionAsync("default");
            if (user is not null)
            {
                IsLoggedIn = true;
                UserDisplayName = user.DisplayName;
                TenantName = user.TenantName;
                Roles = string.Join(", ", user.Roles);
                await Shell.Current.GoToAsync("//dashboard");
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await auth.SignOutAsync();
        IsLoggedIn = false;
        UserDisplayName = "";
        TenantName = "";
        Roles = "";
        await Shell.Current.GoToAsync("//login");
    }
}
