
namespace SocialBoater.Frame.Authentication
{
    public class AuthConstants
    {
        //public const string AuthorityUrl = $"https://login.microsoftonline.com/{TenantId}"; //This is the Workforce URL (Internal)
        public const string AuthorityUrl = "https://SocialBoater.ciamlogin.com";
        public const string ClientId = "7bbedf64-2664-4ba8-b9d8-93a0451a09e7";
        public const string TenantId = "7b26c54a-21d0-4636-9661-7df1996ecb6c";
        public static string[] Scopes { get; set; } = ["api://1b66bd86-96ba-4fa9-b8d7-7f535e9ba42a/user_impersonation", "openid", "profile"];

        public const string IosRedirectUri = "msauth.com.OConnor.SocialBoater://auth";
        public const string AndroidRedirectUri = "msauth://com.OConnor.SocialBoater/4Fj2kfi1JT2U5751II3Kj6JD7sQ%3D";
        public const string WindowsRedirectUri = "http://localhost";

        public const string DomainHint = "domain_hint";

    }
    public enum DomainHints
    {
        Google,
        facebook,
        apple,
        None
    }
}
