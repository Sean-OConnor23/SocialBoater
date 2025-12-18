using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Home;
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
           await Shell.Current.GoToAsync("HomePage");
        }   

        #endregion

        #region Event Handlers

        #endregion

    }
}
