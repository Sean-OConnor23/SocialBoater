using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Home;
using SocialBoater.Pres.Views.Login;
using System.Windows.Input;

namespace SocialBoater.Pres.ViewModels.Login
{
    public partial class LoginPageVm : ObservableObject, ILoginPageVm
    {
        #region Contructors

        public LoginPageVm()
        {

        }

        #endregion

        #region Commands 

        [RelayCommand]
        private async Task LoginButtonClicked()
        {
           await Shell.Current.GoToAsync(nameof(HomePage));
        }   

        [RelayCommand]
        private async Task CreateAccountButtonClicked()
        {
            await Shell.Current.GoToAsync(nameof(CreateAccountPage));
        }

        #endregion

        #region Event Handlers

        #endregion

    }
}
