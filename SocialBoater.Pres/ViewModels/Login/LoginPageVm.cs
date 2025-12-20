using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Home;
using SocialBoater.Pres.Views.Login;

namespace SocialBoater.Pres.ViewModels.Login
{
    public partial class LoginPageVm : ObservableObject, ILoginPageVm
    {
        #region Fields

        private readonly INavigationService _navigation;
        private readonly IAuthService _authService;

        #endregion

        #region Contructors

        public LoginPageVm(INavigationService navigation, IAuthService authService)
        {
            _navigation = navigation;
            _authService = authService;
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
                await _navigation.NavigateToAsync($"//{nameof(HomePage)}");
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
