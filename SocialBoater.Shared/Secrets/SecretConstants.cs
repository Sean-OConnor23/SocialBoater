
namespace SocialBoater.Shared.Secrets
{
    public class SecretConstants
    {
        public const string SocialBoaterDevVaultIdentifier = "https://socialboaterdev.vault.azure.net/";

        public const string FunctionBaseURL = "https://socialboaterfunction-cueqbef4hph7dqbg.eastus-01.azurewebsites.net/api/";

        public const string AndroidGoogleMapsFuncAppIdentifier = $"{FunctionBaseURL}GetAndroidGoogleMapsKey";

        public const string IosGoogleMapsFuncAppIdentifier = $"{FunctionBaseURL}GetIosGoogleMapsKey";

        public enum Keys
        {
            AndroidGoogleMapsKey,
            IOSGoogleMapsKey
        }
    }
}
