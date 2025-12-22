using CommunityToolkit.Mvvm.Input;

namespace SocialBoater.Pres.ViewModels.Login.Interfaces
{
    public interface ILoginPageVm
    {
        public IAsyncRelayCommand Microsoft_LoginButtonClickedCommand { get; }
        public IAsyncRelayCommand Google_LoginButtonClickedCommand { get; }
        public IAsyncRelayCommand Facebook_LoginButtonClickedCommand { get; }
        public IAsyncRelayCommand CreateAccountButtonClickedCommand { get; }
    }
}
