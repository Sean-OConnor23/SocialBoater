
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Identity.Client;
using SocialBoater.Application.Secrets.Interfaces;
using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Pres.Common.Navigation.Interfaces;
using SocialBoater.Pres.ViewModels.Login.Interfaces;
using SocialBoater.Pres.Views.Login;
using SocialBoater.Pres.Views.Map;
using System.Net.Http.Headers;

namespace SocialBoater.Pres.ViewModels.Login
{
    public partial class LoginPageVm : ObservableObject, ILoginPageVm
    {
        #region Fields

        private readonly INavigationService _navigation;
        private readonly IAuthService _authService;
        private readonly ISecretService _secretService;

        #endregion

        #region Contructors

        public LoginPageVm(INavigationService navigation, IAuthService authService, ISecretService service)
        {
            _navigation = navigation;
            _authService = authService;
            _secretService = service;
        }

        #endregion

        #region Commands 

        [RelayCommand]
        private async Task LoginButtonClicked()
        {
            //await _navigation.NavigateToAsync(nameof(HomePage));
            //var authResult = await _authService.SignInAsync();

            //using var client = new HttpClient();
            //// Use the 'Authorization' header instead of a URL key
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            ////if(authResult != null)
            ////{
            //var test1 = client.GetAsync("https://socialboaterfunction-cueqbef4hph7dqbg.eastus-01.azurewebsites.net/api/GetAndroidGoogleMapsKey");
            //var test = await _secretService.GetSecretFromAzureAsync(Shared.Secrets.SecretConstants.Keys.AndroidGoogleMapsKey, Shared.Secrets.SecretConstants.AndroidGoogleMapsFuncAppIdentifier);
            //await _navigation.NavigateToAsync($"//{nameof(MapPage)}");
            ////}
            ///
            // 1. Initialize Public Client
            var ClientId = "7bbedf64-2664-4ba8-b9d8-93a0451a09e7";
            var TenantId = "7b26c54a-21d0-4636-9661-7df1996ecb6c";
            var app = PublicClientApplicationBuilder.Create(ClientId)
                .WithDefaultRedirectUri()
                .WithAuthority(AzureCloudInstance.AzurePublic, TenantId)
                .Build();

            // 2. Acquire Token
            var scopes = new[] { "api://1b66bd86-96ba-4fa9-b8d7-7f535e9ba42a/user_impersonation" };
            AuthenticationResult result;
            try
            {
                // Try silent login first
                var accounts = await app.GetAccountsAsync();
                result = await app.AcquireTokenSilent(scopes, accounts.FirstOrDefault()).ExecuteAsync();
            }
            catch (MsalUiRequiredException)
            {
                // Force interactive login if silent fails
                result = await app.AcquireTokenInteractive(scopes).ExecuteAsync();
            }

            // 3. Call Function App          
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
            var response = await client.GetAsync("https://socialboaterfunction-cueqbef4hph7dqbg.eastus-01.azurewebsites.net/api/GetAndroidGoogleMapsKey");
            if (response.IsSuccessStatusCode)
            {
                var test = response.Content.ReadAsStringAsync();
            }

        }

        [RelayCommand]
        private async Task CreateAccountButtonClicked()
        {
            await _navigation.NavigateToAsync(nameof(CreateAccountPage));
        }

        #endregion

        #region Event Handlers

        #endregion

    }
}
