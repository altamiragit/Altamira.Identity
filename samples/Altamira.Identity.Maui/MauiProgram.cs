using Altamira.Identity.Maui.Pages;
using Altamira.Identity.Maui.Services;
using Altamira.Identity.Maui.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;

namespace Altamira.Identity.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IPublicClientApplication>(sp =>
            PublicClientApplicationBuilder
                .Create(MsalConfig.ClientId)
                .WithTenantId(MsalConfig.TenantId)
                .WithRedirectUri($"msal{MsalConfig.ClientId}://auth")
                .Build());

        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddHttpClient<IdentityApiService>(c =>
            c.BaseAddress = new Uri(MsalConfig.IdentityApiBaseUrl));
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
