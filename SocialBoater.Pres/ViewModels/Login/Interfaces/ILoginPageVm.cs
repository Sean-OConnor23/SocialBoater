using CommunityToolkit.Mvvm.Input;
using SocialBoater.Frame.Authentication;

namespace SocialBoater.Pres.ViewModels.Login.Interfaces
{
    public interface ILoginPageVm
    {
        IAsyncRelayCommand<DomainHints> LoginButtonClickedCommand { get; }
       
        IAsyncRelayCommand CreateAccountButtonClickedCommand { get; }
    }
}
