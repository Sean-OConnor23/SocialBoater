using SocialBoater.Pres.Views.Home;
using SocialBoater.Pres.Views.Login;

namespace SocialBoater.Pres
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(CreateAccountPage), typeof(CreateAccountPage));
        }
    }
}
