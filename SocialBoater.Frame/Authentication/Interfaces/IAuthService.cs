using static SocialBoater.Frame.Authentication.AuthConstants;

namespace SocialBoater.Frame.Authentication.Interfaces
{
    public interface IAuthService
    {
        Task<bool> SignInAsync(DomainHints hint = DomainHints.None);
        Task<bool> AttemptSilentSignIn();
        Task SignOutAsync();
    }
}
