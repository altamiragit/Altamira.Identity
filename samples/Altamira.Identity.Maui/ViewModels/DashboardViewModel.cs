using Altamira.Identity.Application.DTOs;
using Altamira.Identity.Maui.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Altamira.Identity.Maui.ViewModels;

public partial class DashboardViewModel(IdentityApiService api) : ObservableObject
{
    [ObservableProperty]
    private UserDto? _user;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            User = await api.GetCurrentUserAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }
}
