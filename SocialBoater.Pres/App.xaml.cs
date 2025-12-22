using SocialBoater.Pres.Views.Login;

namespace SocialBoater.Pres
{
    public partial class App : IApplication
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new LoadingPage());
        }
    }
}