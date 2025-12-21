
using SocialBoater.Shared.Secrets;

namespace SocialBoater.Application.Secrets.Interfaces
{
    public interface ISecretService
    {
        Task<string> GetSecretFromAzureAsync(SecretConstants.Keys key, string functionAppUrl);
        Task SaveSecretLocally(SecretConstants.Keys key, string secretValue);

        Task<string> ReadLocalSecret(SecretConstants.Keys key);
    }
}
