using Microsoft.Identity.Client;
using SocialBoater.Frame.Authentication.Interfaces;
using static SocialBoater.Frame.Authentication.AuthConstants;
using SocialBoater.Frame.Data.Interfaces;
using SocialBoater.Shared.Models;

namespace SocialBoater.Frame.Authentication
{
    public class AuthService : IAuthService
    {

        #region Fields

        private readonly IDataService _dataService;
        private readonly IPublicClientApplication _pca;
        private AuthenticationResult? _authResult;
        private CancellationTokenSource cts;

        #endregion

        #region Constructors

        public AuthService(IDataService dataService)
        { 
            _dataService = dataService;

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

        #endregion

        #region Methods

        public async Task<bool> SignInAsync(DomainHints hint = DomainHints.None)
        {
            try
            {
                cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
                var extraParams = new Dictionary<string, (string value, bool includeInCacheKey)>();
                if (hint != DomainHints.None) extraParams.Add(DomainHint, (hint.ToString(), false));

                // If silent sign-in fails, prompt the user for credentials
                _authResult = await _pca.AcquireTokenInteractive(Scopes)
                    //#if ANDROID || IOS
                    //                    .WithUseEmbeddedWebView(true)
                    //#endif
                    .WithPrompt(Prompt.NoPrompt)
                    .WithExtraQueryParameters(extraParams)
                    .ExecuteAsync(cts.Token);

                if(_dataService.GetByIdAsync<UserProfile>("UserProfile", _authResult.UniqueId) != null)
                {
                    await _dataService.AddAsync<UserProfile>("UserProfile", new UserProfile()
                    {
                        OID = _authResult.UniqueId,
                        Name = _authResult.Account.Username
                    });
                }

                await SecureStorage.Default.SetAsync("socialboater_token", _authResult.AccessToken);

            }
            catch(OperationCanceledException ex)
            {
                await Application.Current!.Windows[0].Page!.DisplayAlert("Timed Out", "Login took too long or was closed.", "OK");
                cts.Cancel();
                cts.Dispose();
            }
            catch (MsalClientException ex) when (ex.ErrorCode == "user_cancelled")
            {
                // User closed the browser/cancelled flow
                // Log this as a normal cancellation, not an error
                Console.WriteLine("Authentication cancelled by user.");
                
            }
            catch (Exception ex)
            {
                // Handle other errors (network, configuration, etc.)
                // Log the full exception for debugging
                Console.WriteLine($"Authentication Error: {ex.Message}");
                
            }
            
            return _authResult != null;
            
        }

        public async Task<bool> AttemptSilentSignIn()
        {
            var success = true;

            IEnumerable<IAccount> accounts = await _pca.GetAccountsAsync();
            
            try
            {
                _authResult = await _pca.AcquireTokenSilent(Scopes, accounts.FirstOrDefault())
                                     .ExecuteAsync();

                await SecureStorage.Default.SetAsync("socialboater_token", _authResult.AccessToken);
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

        #endregion
    }
}
