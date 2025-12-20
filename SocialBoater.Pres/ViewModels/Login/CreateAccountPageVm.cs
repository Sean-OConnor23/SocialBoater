using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.ViewModels.Login.Interfaces;

namespace SocialBoater.Pres.ViewModels.Login
{
    public partial class CreateAccountPageVm : ObservableObject, ICreateAccountPageVm
    {
        #region Properties and Fields

        private readonly INavigationService _navigation;

        [ObservableProperty]
        public partial string UserName { get; set; }

        [ObservableProperty]
        public partial string Password { get; set; }

        [ObservableProperty]
        public partial string ConfirmPassword { get; set; }

        #endregion


        #region Contructors

        public CreateAccountPageVm(INavigationService navigation)
        {
            _navigation = navigation;
        }

        #endregion

        #region Properties

        #endregion

        #region Commands

        [RelayCommand]
        private async Task CreateAccountButtonClicked()
        {
            
        }

        #endregion
    }
}
