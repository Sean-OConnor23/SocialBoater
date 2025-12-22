using static SocialBoater.Frame.Authentication.AuthConstants;

namespace SocialBoater.Frame.Authentication.Interfaces
{
    public interface IAuthService
    {
        HttpClient ClientUser { get; set; }
        Task SignInAsync(DomainHints hint = DomainHints.None);
        Task<bool> AttemptSilentSignIn();
        Task SignOutAsync();
    }
}
