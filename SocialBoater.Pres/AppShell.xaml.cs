using SocialBoater.Pres.Views.Map;
using SocialBoater.Pres.Views.Login;

namespace SocialBoater.Pres
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            #region Route Registrations

            Routing.RegisterRoute(nameof(MapPage), typeof(MapPage));
            Routing.RegisterRoute(nameof(CreateAccountPage), typeof(CreateAccountPage));

            #endregion

        }
    }
}
