using SocialBoater.Pres.ViewModels.Login.Interfaces;

namespace SocialBoater.Pres.Views.Login;

public partial class CreateAccountPage : ContentPage
{
	public CreateAccountPage(ICreateAccountPageVm viewModel)
	{
		InitializeComponent();

        BindingContext = viewModel;
        
    }
}