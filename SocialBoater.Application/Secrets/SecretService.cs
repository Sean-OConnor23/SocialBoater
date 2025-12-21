using Microsoft.Maui.Storage;
using SocialBoater.Application.Secrets.Interfaces;
using SocialBoater.Shared.Secrets;

namespace SocialBoater.Application.Secrets
{
    public class SecretService : ISecretService
    {
        // Reusing the same HttpClient instance is recommended for mobile apps
        private static readonly HttpClient _httpClient = new HttpClient();

        public async Task<string> GetSecretFromAzureAsync(SecretConstants.Keys key, string functionAppUrl)
        {
            // Replace with the URL you copied from the Azure Portal
            string functionUrl = functionAppUrl;

            try
            {
                var response = await _httpClient.GetAsync(functionUrl);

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

    }

}
