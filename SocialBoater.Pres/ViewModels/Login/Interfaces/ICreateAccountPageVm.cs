
using CommunityToolkit.Mvvm.Input;

namespace SocialBoater.Pres.ViewModels.Login.Interfaces
{
    public interface ICreateAccountPageVm
    {
        string UserName { get; set; }
        string Password { get; set; }
        string ConfirmPassword { get; set; }
        public IAsyncRelayCommand CreateAccountButtonClickedCommand { get; }
    }
}
