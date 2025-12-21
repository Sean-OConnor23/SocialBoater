using Microsoft.Extensions.Logging;
using SocialBoater.Pres.ViewModels.Login;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Login;
using SocialBoater.Pres.ViewModels.Map;
using SocialBoater.Pres.ViewModels.Map.Interfaces;
using SocialBoater.Pres.Views.Map;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.Common.Navigation;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Frame.Authentication;
using SocialBoater.Pres.ViewModels.Settings.Interfaces;
using SocialBoater.Pres.ViewModels.Settings;
using SocialBoater.Frame.Map.Interfaces;
using SocialBoater.Frame.Map;
using SocialBoater.Pres.ViewModels.Home.Interfaces;
using SocialBoater.Pres.ViewModels.Home;
using SocialBoater.Application.Secrets;
using SocialBoater.Application.Secrets.Interfaces;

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

            #region Singleton

            //Navigation Service
            builder.Services.AddSingleton<INavigationService, NavigationService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IMapService, MapService>();
            builder.Services.AddSingleton<ISecretService, SecretService>();
            #endregion

            #region Transient

            // Registering ViewModels for Login Page Components
            builder.Services.AddTransient<ILoginPageVm, LoginPageVm>();
            builder.Services.AddTransient<ICreateAccountPageVm, CreateAccountPageVm>();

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

            return builder.Build();
        }
    }
}
