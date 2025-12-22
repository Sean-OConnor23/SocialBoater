using Microsoft.Identity.Client;
using SocialBoater.Frame.Authentication.Interfaces;
using System.Net.Http.Headers;
using static SocialBoater.Frame.Authentication.AuthConstants;

namespace SocialBoater.Frame.Authentication
{
    public class AuthService : IAuthService
    {

        #region Fields

        private readonly IPublicClientApplication _pca;
        private AuthenticationResult? _authResult;

        #endregion

        #region Constructors

        public AuthService()
        {
            ClientUser = new HttpClient();

            var redirectUri = GetRedirectUri();
            _pca = PublicClientApplicationBuilder.Create(ClientId)
                .WithAuthority(AuthorityUrl)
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

        public async Task SignInAsync(DomainHints hint = DomainHints.None)
        {
           
            var extraParams = new Dictionary<string, (string value, bool includeInCacheKey)>();
            if (hint != DomainHints.None) extraParams.Add(DomainHint, (hint.ToString(), false));

            // If silent sign-in fails, prompt the user for credentials
            _authResult = await _pca.AcquireTokenInteractive(Scopes)
                //#if ANDROID || IOS
                //                    .WithUseEmbeddedWebView(true)
                //#endif
                .WithPrompt(Prompt.NoPrompt)
                .WithExtraQueryParameters(extraParams)
                .ExecuteAsync();

            GetHttpClient(_authResult);
        }

        public async Task<bool> AttemptSilentSignIn()
        {
            var success = true;

            IEnumerable<IAccount> accounts = await _pca.GetAccountsAsync();
            
            try
            {
                _authResult = await _pca.AcquireTokenSilent(Scopes, accounts.FirstOrDefault())
                                     .ExecuteAsync();

                GetHttpClient(_authResult);
            }
            catch (MsalUiRequiredException)
            {
                success = false;
            }

            return success;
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
