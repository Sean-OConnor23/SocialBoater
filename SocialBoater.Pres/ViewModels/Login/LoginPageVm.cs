using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialBoater.Application.Secrets.Interfaces;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Frame.Authentication;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Login;
using SocialBoater.Pres.Views.Map;
using static SocialBoater.Frame.Authentication.AuthConstants;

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
        private async Task LoginButtonClicked(DomainHints hint)
        {
            await _authService.SignInAsync(hint);

            await _navigation.NavigateToAsync($"//{nameof(MapPage)}");
            //var test = await _secretService
            //    .GetSecretFromAzureAsync(SecretConstants.IosGoogleMapsFuncAppIdentifier);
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
