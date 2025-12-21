using Microsoft.Identity.Client;
using SocialBoater.Frame.Authentication.Interfaces;

namespace SocialBoater.Frame.Authentication
{
    public class AuthService : IAuthService
    {

        #region Fields

        private readonly string _clientId = "7bbedf64-2664-4ba8-b9d8-93a0451a09e7";
        private readonly string _tenantId = "7b26c54a-21d0-4636-9661-7df1996ecb6c";
        //private readonly string _apiClientId = "1b66bd86-96ba-4fa9-b8d7-7f535e9ba42a";
        private readonly string _authority;
        private readonly IPublicClientApplication _pca;

        private readonly string[] _scopes = 
        {
            //"User.Read",        // Allows reading the signed-in user's full profile
            //"openid",           // Required for OIDC authentication
            //"profile",          // Access to name and preferred username
            //"email",            // Access to user's primary email
            //"offline_access"    // Allows for refresh tokens to keep user logged in
            "api://1b66bd86-96ba-4fa9-b8d7-7f535e9ba42a/user_impersonation"
        };

        #endregion

        #region Constructors

        public AuthService()
        {


            var redirectUri = GetRedirectUri();
            //_authority = $"https://{_tenantId}.ciamlogin.com/";
            _authority = $"https://login.microsoftonline.com/{_tenantId}";
            _pca = PublicClientApplicationBuilder.Create(_clientId)
                .WithAuthority(_authority)
                .WithRedirectUri(redirectUri)
#if IOS
                .WithIosKeychainSecurityGroup("com.microsoft.adalcache")
#elif ANDROID
                .WithParentActivityOrWindow(() => Platform.CurrentActivity) 
#endif
                .Build();
        }

#endregion

        #region Properties

        #endregion

        #region Methods

        public async Task<AuthenticationResult> SignInAsync()
        {
            IEnumerable<IAccount> accounts = await _pca.GetAccountsAsync();
           
            try
            {
                // Attempt to sign in silently if a token exists in cache
                return await _pca.AcquireTokenSilent(_scopes, accounts.FirstOrDefault())
                                 .ExecuteAsync();
            }
            catch (MsalUiRequiredException)
            {
                // If silent sign-in fails, prompt the user for credentials
                return await _pca.AcquireTokenInteractive(_scopes)
                    .ExecuteAsync();
            }
        }

        public async Task SignOutAsync()
        {
            var accounts = await _pca.GetAccountsAsync();
            foreach (var account in accounts)
            {
                await _pca.RemoveAsync(account);
            }
        }


        private string GetRedirectUri()
        {
            var redirectUri = string.Empty;
#if ANDROID
            redirectUri = "msauth://com.OConnor.SocialBoater/4Fj2kfi1JT2U5751II3Kj6JD7sQ%3D";
#elif IOS
            redirectUri = "msauth.com.OConnor.SocialBoater://auth";
#else
            //redirectUri = "https://login.microsoftonline.com/common/oauth2/nativeclient";
            redirectUri = "http://localhost";
#endif
            return redirectUri;
        }

#endregion
    }
}
