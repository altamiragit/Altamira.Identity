using Microsoft.Identity.Client;

namespace Altamira.Identity.Maui.Services;

public class AuthService(IPublicClientApplication pca)
{
    public async Task<AuthenticationResult> SignInAsync()
    {
        try
        {
            var accounts = await pca.GetAccountsAsync();
            return await pca.AcquireTokenSilent(MsalConfig.Scopes, accounts.FirstOrDefault())
                .ExecuteAsync();
        }
        catch (MsalUiRequiredException)
        {
            return await pca.AcquireTokenInteractive(MsalConfig.Scopes)
                .ExecuteAsync();
        }
    }

    public async Task SignOutAsync()
    {
        var accounts = await pca.GetAccountsAsync();
        foreach (var account in accounts)
        {
            await pca.RemoveAsync(account);
        }
    }

    public async Task<string> GetAccessTokenSilentAsync()
    {
        var accounts = await pca.GetAccountsAsync();
        var result = await pca.AcquireTokenSilent(MsalConfig.Scopes, accounts.FirstOrDefault())
            .ExecuteAsync();
        return result.AccessToken;
    }

    public async Task<IAccount?> GetCurrentAccountAsync()
    {
        var accounts = await pca.GetAccountsAsync();
        return accounts.FirstOrDefault();
    }
}
