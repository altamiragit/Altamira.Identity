using Altamira.Identity.Application.DTOs;

namespace Altamira.Identity.Blazor.Services;

public class IdentityStateProvider
{
    public UserDto? CurrentUser { get; set; }
    public bool IsLoaded { get; set; }
}
