using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Home;
using SocialBoater.Pres.Views.Login;

namespace SocialBoater.Pres.ViewModels.Login
{
    public class LoadingPageVm : ILoadingPageVm
    {
        private readonly INavigationService _navigation;
        private readonly IAuthService _authService;
        public LoadingPageVm(INavigationService navigation, IAuthService auth) 
        {
            _navigation = navigation;
            _authService = auth;
        }
        public async Task CheckLoginStateAsync()
        {
            bool isAuthenticated = await _authService.AttemptSilentSignIn();

            if (isAuthenticated)
            {
                Microsoft.Maui.Controls.Application.Current?.Windows[0].Page = new AppShell();
                
            }
            else
            {
                Microsoft.Maui.Controls.Application.Current?.Windows[0].Page = new LoginPage();
            }
        }
    }
}
