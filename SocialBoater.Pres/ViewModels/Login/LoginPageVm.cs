
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Identity.Client;
using SocialBoater.Application.Secrets.Interfaces;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Login;
using SocialBoater.Pres.Views.Map;
using SocialBoater.Shared.Secrets;
using System.Net.Http.Headers;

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
        private async Task Microsoft_LoginButtonClicked()
        {
            await _authService.Microsoft_SignInAsync();

            await _navigation.NavigateToAsync($"//{nameof(MapPage)}");
            //var test = await _secretService
            //    .GetSecretFromAzureAsync(SecretConstants.IosGoogleMapsFuncAppIdentifier);
        }

        [RelayCommand]
        private async Task Google_LoginButtonClicked()
        {
            await _authService.Google_SignInAsync();

            await _navigation.NavigateToAsync($"//{nameof(MapPage)}");
        }

        [RelayCommand]
        private async Task Facebook_LoginButtonClicked()
        {
            await _authService.Facebook_SignInAsync();

            await _navigation.NavigateToAsync($"//{nameof(MapPage)}");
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
