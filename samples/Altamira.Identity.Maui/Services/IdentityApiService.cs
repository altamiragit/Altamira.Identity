using System.Net.Http.Headers;
using System.Net.Http.Json;
using Altamira.Identity.Application.DTOs;

namespace Altamira.Identity.Maui.Services;

public class IdentityApiService(HttpClient http, AuthService auth)
{
    private async Task AttachTokenAsync()
    {
        var token = await auth.GetAccessTokenSilentAsync();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        await AttachTokenAsync();
        return await http.GetFromJsonAsync<UserDto>("/api/identity/me");
    }

    public async Task<UserDto?> ProvisionAsync(string tenantSlug)
    {
        await AttachTokenAsync();
        var response = await http.PostAsJsonAsync("/api/identity/provision", new
        {
            EntraObjectId = "",
            Email = "",
            DisplayName = "",
            TenantSlug = tenantSlug
        });
        return await response.Content.ReadFromJsonAsync<UserDto>();
    }
}
