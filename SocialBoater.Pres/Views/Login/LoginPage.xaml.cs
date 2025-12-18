using SocialBoater.Pres.ViewModels.Login.Interfaces;

namespace SocialBoater.Pres.Views.Login;

public partial class LoginPage : ContentPage
{
	public LoginPage(ILoginPageVm viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
    }

    private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {

    }
}