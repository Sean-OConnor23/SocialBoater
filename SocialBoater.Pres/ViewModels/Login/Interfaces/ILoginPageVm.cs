using CommunityToolkit.Mvvm.Input;

namespace SocialBoater.Pres.ViewModels.Login.Interfaces
{
    public interface ILoginPageVm
    {
        public IAsyncRelayCommand LoginButtonClickedCommand { get; }
        public IAsyncRelayCommand CreateAccountButtonClickedCommand { get; }
    }
}
