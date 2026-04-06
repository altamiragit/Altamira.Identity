using System.Net.Http.Headers;
using System.Net.Http.Json;
using Altamira.Identity.Application.DTOs;
using Altamira.Identity.Core.Entities;
using Microsoft.Identity.Web;

namespace Altamira.Identity.Blazor.Services;

public class IdentityApiClient(HttpClient http, ITokenAcquisition tokenAcquisition)
{
    private async Task AttachTokenAsync()
    {
        var token = await tokenAcquisition.GetAccessTokenForUserAsync(["api://YOUR_CLIENT_ID/access_as_user"]);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        await AttachTokenAsync();
        return await http.GetFromJsonAsync<UserDto>("/api/identity/me");
    }

    public async Task<List<UserDto>> GetTenantUsersAsync(Guid tenantId)
    {
        await AttachTokenAsync();
        return await http.GetFromJsonAsync<List<UserDto>>($"/api/identity/tenants/{tenantId}/users") ?? [];
    }

    public async Task AssignRoleAsync(Guid tenantId, Guid userId, RoleType role)
    {
        await AttachTokenAsync();
        await http.PostAsJsonAsync($"/api/identity/tenants/{tenantId}/users/{userId}/roles",
            new { Role = role.ToString() });
    }

    public async Task<UserDto?> ProvisionCurrentUserAsync(string tenantSlug)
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

    public async Task<List<TenantDto>> GetTenantsAsync()
    {
        await AttachTokenAsync();
        return await http.GetFromJsonAsync<List<TenantDto>>("/api/identity/tenants") ?? [];
    }

    public async Task<TenantDto?> CreateTenantAsync(string name, string slug)
    {
        await AttachTokenAsync();
        var response = await http.PostAsJsonAsync("/api/identity/tenants", new { Name = name, Slug = slug });
        return await response.Content.ReadFromJsonAsync<TenantDto>();
    }
}
