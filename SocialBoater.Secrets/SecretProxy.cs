// In Azure Function project (HTTP Trigger)
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using SocialBoater.Shared.Secrets;

public class SecretProxy
{
    [Function("GetAndroidGoogleMapsKey")]
    public async Task<HttpResponseData> RunAndroidGoogleMaps([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
    {
        // 1. Connect to Key Vault using Managed Identity
        var client = new SecretClient(new Uri(SecretConstants.SocialBoaterDevVaultIdentifier), new DefaultAzureCredential());

        // 2. Fetch the secret
        KeyVaultSecret secret = await client.GetSecretAsync(SecretConstants.Keys.AndroidGoogleMapsKey.ToString());

        // 3. Create the shared model
        var result = new SecretResponse
        {
            SecretValue = secret.Value,
            RetrievedAt = DateTime.UtcNow
        };

        // 4. Return as JSON
        var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
        await response.WriteAsJsonAsync(result);
        return response;
    }

    [Function("GetIosGoogleMapsKey")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
    {
        // 1. Connect to Key Vault using Managed Identity
        var client = new SecretClient(new Uri(SecretConstants.SocialBoaterDevVaultIdentifier), new DefaultAzureCredential());

        // 2. Fetch the secret
        KeyVaultSecret secret = await client.GetSecretAsync(SecretConstants.Keys.IOSGoogleMapsKey.ToString());

        // 3. Create the shared model
        var result = new SecretResponse
        {
            SecretValue = secret.Value,
            RetrievedAt = DateTime.UtcNow
        };

        // 4. Return as JSON
        var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
        await response.WriteAsJsonAsync(result);
        return response;
    }
}
