
namespace SocialBoater.Frame.Authentication.Handlers
{
    public class AuthHeaderHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // 1. Grabs the token out of the 'auth_token' locker
            var token = await SecureStorage.Default.GetAsync("socialboater_token");

            // 2. If it found a token, it attaches it to the "Authorization" header
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            // 3. Sends the request on its way to your Azure API
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
