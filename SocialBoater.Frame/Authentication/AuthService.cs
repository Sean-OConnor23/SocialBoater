using Microsoft.Identity.Client;
using SocialBoater.Frame.Authentication.Interfaces;
using System.Net.Http.Headers;

namespace SocialBoater.Frame.Authentication
{
    public class AuthService : IAuthService
    {

        #region Fields

        private readonly IPublicClientApplication _pca;

        #endregion

        #region Constructors

        public AuthService()
        {
            ClientUser = new HttpClient();

            var redirectUri = GetRedirectUri();
            _pca = PublicClientApplicationBuilder.Create(AuthConstants.ClientId)
                .WithAuthority(AuthConstants.AuthorityUrl)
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

        public HttpClient ClientUser { get; set; }

        #endregion

        #region Methods

        public async Task Microsoft_SignInAsync()
        {
            IEnumerable<IAccount> accounts = await _pca.GetAccountsAsync();
            AuthenticationResult? authResult;
            try
            {
                // Attempt to sign in silently if a token exists in cache
                authResult =  await _pca.AcquireTokenSilent(AuthConstants.Scopes, accounts.FirstOrDefault())
                                 .ExecuteAsync();
            }
            catch (MsalUiRequiredException)
            {
                // If silent sign-in fails, prompt the user for credentials
                authResult = await _pca.AcquireTokenInteractive(AuthConstants.Scopes)
                    .ExecuteAsync();
            }

            GetHttpClient(authResult);
            
        }

        public async Task Google_SignInAsync()
        {
            AuthenticationResult? authResult;

            var extraParams = new Dictionary<string, (string value, bool includeInCacheKey)>
            {
                { "domain_hint", ("Google", false)}
            };

            authResult = await _pca.AcquireTokenInteractive(AuthConstants.Scopes)
                .WithPrompt(Prompt.NoPrompt)
                .WithExtraQueryParameters(extraParams).ExecuteAsync();

            GetHttpClient(authResult);
        }

        public async Task Facebook_SignInAsync()
        {
            AuthenticationResult? authResult;

            var extraParams = new Dictionary<string, (string value, bool includeInCacheKey)>
            {
                { "domain_hint", ("facebook", false)}
            };

            authResult = await _pca.AcquireTokenInteractive(AuthConstants.Scopes)
                .WithPrompt(Prompt.NoPrompt)
                .WithExtraQueryParameters(extraParams).ExecuteAsync();

            GetHttpClient(authResult);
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
            redirectUri = AuthConstants.AndroidRedirectUri;
#elif IOS
            redirectUri = AuthConstants.IosRedirectUri;
#else
            redirectUri = AuthConstants.WindowsRedirectUri;
#endif
            return redirectUri;
        }

        private void GetHttpClient(AuthenticationResult authResult)
        {
            ClientUser.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
        }


        #endregion
    }
}
