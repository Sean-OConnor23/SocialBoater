using SocialBoater.Pres.Views.Home;

namespace SocialBoater.Pres
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("HomePage", typeof(HomePage));
        }
    }
}
