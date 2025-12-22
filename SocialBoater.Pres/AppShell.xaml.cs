using SocialBoater.Pres.Views.Map;
using SocialBoater.Pres.Views.Login;
using SocialBoater.Pres.Views.Home;

namespace SocialBoater.Pres
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            #region Route Registrations


            //Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(CreateAccountPage), typeof(CreateAccountPage));

            #endregion

        }
    }
}
