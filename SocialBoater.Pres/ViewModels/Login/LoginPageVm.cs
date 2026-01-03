using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialBoater.Application.Secrets.Interfaces;
using SocialBoater.Frame.Authentication;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Frame.Data.Interfaces;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Login;
using SocialBoater.Pres.Views.Map;
using SocialBoater.Shared.Models;
using static SocialBoater.Frame.Authentication.AuthConstants;

namespace SocialBoater.Pres.ViewModels.Login
{
    public partial class LoginPageVm : ObservableObject, ILoginPageVm
    {
        #region Fields

        private readonly INavigationService _navigation;
        private readonly IAuthService _authService;
        private readonly ISecretService _secretService;
        private readonly IDataService _dataService;

        #endregion

        #region Contructors

        public LoginPageVm(INavigationService navigation, IAuthService authService, ISecretService service, IDataService dataService)
        {
            _navigation = navigation;
            _authService = authService;
            _secretService = service;
            _dataService = dataService;
        }

        #endregion

        #region Commands 

        [RelayCommand]
        private async Task LoginButtonClicked(DomainHints hint)
        { 
            if (await _authService.SignInAsync(hint))
            {
                //Not adding to db
                var userProfile = await _dataService.AddAsync<UserProfile>("/api/UserProfiles", new UserProfile { OID = "Test", Name = "Test", Email = "sfoconn", Birthday = DateTime.Now });
                Microsoft.Maui.Controls.Application.Current?.Windows[0].Page = new AppShell();
            }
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
