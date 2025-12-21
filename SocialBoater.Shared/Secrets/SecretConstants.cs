
namespace SocialBoater.Shared.Secrets
{
    public class SecretConstants
    {
        public const string SocialBoaterDevVaultIdentifier = "https://socialboaterdev.vault.azure.net/";

        public const string FunctionBaseURL = "https://socialboaterfunction-cueqbef4hph7dqbg.eastus-01.azurewebsites.net/api/";
        //public const string FunctionHostKey = "?code=BcGP9YNQ_EdVRQbogKaKlTwnFdQo2KmUA7SNtgAIjqlHAzFudAqLNw==";

        public const string AndroidGoogleMapsFuncAppIdentifier = "https://socialboaterfunction-cueqbef4hph7dqbg.eastus-01.azurewebsites.net/api/GetAndroidGoogleMapsKey";

        //public const string IosGoogleMapsFuncAppIdentifier = $"{FunctionBaseURL}GetIosGoogleMapsKey{FunctionHostKey}";

        public enum Keys
        {
            AndroidGoogleMapsKey,
            IOSGoogleMapsKey
        }
    }
}
