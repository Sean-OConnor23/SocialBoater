using SocialBoater.Application.Secrets.Interfaces;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Shared.Secrets;

namespace SocialBoater.Application.Secrets
{
    //Example Usage: test = await _secretService.GetSecretFromAzureAsync(SecretConstants.IosGoogleMapsFuncAppIdentifier);

    public class SecretService : ISecretService
    {
        #region Fields

        private readonly IAuthService _authService;
        private readonly HttpClient _httpClient;

        #endregion

        #region Constructors

        public SecretService(IAuthService authService, HttpClient httpClient)
        {
            _authService = authService;
            _httpClient = httpClient;
        }

        #endregion

        #region Methods

        public async Task<string> GetSecretFromAzureAsync(string functionAppUrl)
        {
            try
            {
                //May have to figure out how to append base URL defined in MauiProgram.cs to specific function URL
                var response = await _httpClient.GetAsync(functionAppUrl);

                if (response.IsSuccessStatusCode)
                {
                    // The secret value is returned as a plain string in this example
                    return await response.Content.ReadAsStringAsync();
                }
                return null;
            }
            catch (Exception ex)
            {
                // Log the error (e.g., connectivity issues)
                return null;
            }
        }

        public async Task SaveSecretLocally(SecretConstants.Keys key, string secretValue)
        {
             await SecureStorage.Default.SetAsync(key.ToString(), secretValue);
        }

        public async Task<string> ReadLocalSecret(SecretConstants.Keys key)
        {
            return await SecureStorage.Default.GetAsync(key.ToString()) ?? string.Empty;
        }

        #endregion

    }

}
