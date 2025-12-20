using Foundation;
using Microsoft.Identity.Client;
using UIKit;

namespace SocialBoater.Pres
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        // Required for MSAL to handle the redirect from the browser back to the app
        public override bool OpenUrl(UIApplication app, NSUrl url, NSDictionary options)
        {
            if (AuthenticationContinuationHelper.IsBrokerResponse(null))
            {
                AuthenticationContinuationHelper.SetBrokerContinuationEventArgs(url);
                return true;
            }
            return base.OpenUrl(app, url, options);
        }
    }
}
