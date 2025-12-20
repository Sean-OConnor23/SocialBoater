using Microsoft.Identity.Client;
using SocialBoater.Frame.Authentication.Interfaces;

namespace SocialBoater.Frame.Authentication
{
    public class AuthService : IAuthService
    {

        #region Fields

        private readonly string _clientId = "3a694dc9-2611-4dc4-97c8-34e302f1fb31";
        private readonly string _tenantId = "57470e77-9005-4e59-84e1-0448c411b063";
        private readonly string _authority;
        private readonly IPublicClientApplication _pca;

        private readonly string[] _scopes = 
        {
            "User.Read",        // Allows reading the signed-in user's full profile
            "openid",           // Required for OIDC authentication
            "profile",          // Access to name and preferred username
            "email",            // Access to user's primary email
            "offline_access"    // Allows for refresh tokens to keep user logged in
        };

        #endregion

        #region Constructors

        public AuthService()
        {


            var redirectUri = GetRedirectUri();
            //_authority = $"https://{_tenantId}.ciamlogin.com/";
            _authority = $"https://login.microsoftonline.com/{_tenantId}/v2.0";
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
