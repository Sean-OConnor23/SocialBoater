using Microsoft.Extensions.Logging;
using SocialBoater.Application.Secrets;
using SocialBoater.Application.Secrets.Interfaces;
using SocialBoater.Frame.Authentication;
using SocialBoater.Frame.Authentication.Handlers;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Frame.Data;
using SocialBoater.Frame.Data.Interfaces;
using SocialBoater.Frame.Map;
using SocialBoater.Frame.Map.Interfaces;
using SocialBoater.Pres.Common.Navigation;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.Common.ServiceHelper;
using SocialBoater.Pres.ViewModels.Home;
using SocialBoater.Pres.ViewModels.Home.Interfaces;
using SocialBoater.Pres.ViewModels.Login;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.ViewModels.Map;
using SocialBoater.Pres.ViewModels.Map.Interfaces;
using SocialBoater.Pres.ViewModels.Settings;
using SocialBoater.Pres.ViewModels.Settings.Interfaces;

namespace SocialBoater.Pres
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
#if ANDROID || IOS
                .UseMauiMaps()
#endif
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });


            builder.Services.AddTransient<AuthHeaderHandler>();

            //Injecting HTTP Client for Data Service
            builder.Services.AddHttpClient<IDataService, DataService>(client => {
                client.BaseAddress = new Uri("https://socialboaterdb20260102144627-cwhdeba5fnh8f5cv.canadacentral-01.azurewebsites.net");
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();

            //Injecting HTTP Client for Secret Service
            builder.Services.AddHttpClient<ISecretService, SecretService>(client => {
                client.BaseAddress = new Uri("https://socialboaterfunction-cueqbef4hph7dqbg.eastus-01.azurewebsites.net");
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();


            #region Singleton

            //Navigation Service
            builder.Services.AddSingleton<INavigationService, NavigationService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IMapService, MapService>();
            builder.Services.AddSingleton<ISecretService, SecretService>();
            #endregion

            #region Transient

            // Registering ViewModels for Login Page Components
            builder.Services.AddSingleton<ILoginPageVm, LoginPageVm>();
            builder.Services.AddTransient<ICreateAccountPageVm, CreateAccountPageVm>();
            builder.Services.AddTransient<ILoadingPageVm, LoadingPageVm>();

            //Reistering ViewModels for Map Page Components
            builder.Services.AddTransient<IMapPageVm, MapPageVm>();

            //Reistering ViewModels for Settings Page Components
            builder.Services.AddTransient<ISettingsPageVm, SettingsPageVm>();

            //Reistering ViewModels for Home Page Components
            builder.Services.AddTransient<IHomePageVm, HomePageVm>();

            #endregion
            
#if DEBUG
            builder.Logging.AddDebug();
#endif
            var app = builder.Build();

            ServiceHelper.Initialize(app.Services);

            return app;
        }
    }
}
