using Microsoft.Extensions.Logging;
using SocialBoater.Pres.ViewModels.Login;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Login;
using SocialBoater.Pres.ViewModels.Home;
using SocialBoater.Pres.ViewModels.Home.Interfaces;
using SocialBoater.Pres.Views.Home;

namespace SocialBoater.Pres
{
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

            // Registering Views and ViewModels for Login Page Components
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<ILoginPageVm, LoginPageVm>();
            builder.Services.AddTransient<CreateAccountPage>();
            builder.Services.AddTransient<ICreateAccountPageVm, CreateAccountPageVm>();

            //Reistering Views and ViewModels for Home Page Components
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<IHomePageVm, HomePageVm>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
