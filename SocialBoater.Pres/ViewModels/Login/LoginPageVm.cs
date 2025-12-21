using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Map;
using SocialBoater.Pres.Views.Login;
using SocialBoater.Application.Secrets.Interfaces;

namespace SocialBoater.Pres.ViewModels.Login
{
    public partial class LoginPageVm : ObservableObject, ILoginPageVm
    {
        #region Fields

        private readonly INavigationService _navigation;
        private readonly IAuthService _authService;
        private readonly ISecretService _secretService;

        #endregion

        #region Contructors

        public LoginPageVm(INavigationService navigation, IAuthService authService, ISecretService service)
        {
            _navigation = navigation;
            _authService = authService;
            _secretService = service;
        }

        #endregion

        #region Commands 

        [RelayCommand]
        private async Task LoginButtonClicked()
        {
            //await _navigation.NavigateToAsync(nameof(HomePage));
            //var authResult = await _authService.SignInAsync();

            //if(authResult != null)
            //{
            //var test = await _secretService.GetSecretFromAzureAsync(Shared.Secrets.SecretConstants.Keys.AndroidGoogleMapsKey, Shared.Secrets.SecretConstants.AndroidGoogleMapsFuncAppIdentifier);
            await _navigation.NavigateToAsync($"//{nameof(MapPage)}");
            //}
        }   

        [RelayCommand]
        private async Task CreateAccountButtonClicked()
        {
            await _navigation.NavigateToAsync(nameof(CreateAccountPage));
        }

        #endregion

        #region Event Handlers

        #endregion

    }
}
