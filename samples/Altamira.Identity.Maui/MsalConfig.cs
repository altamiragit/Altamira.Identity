namespace Altamira.Identity.Maui;

public static class MsalConfig
{
    public const string ClientId = "YOUR_MAUI_CLIENT_ID";
    public const string TenantId = "YOUR_ENTRA_TENANT_ID";
    public const string IdentityApiScope = "api://YOUR_API_CLIENT_ID/access_as_user";
    public static readonly string[] Scopes = [IdentityApiScope];
    public const string IdentityApiBaseUrl = "https://localhost:7001";
}
