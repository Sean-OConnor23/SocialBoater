using SocialBoater.Pres.ViewModels.Home.Interfaces;

namespace SocialBoater.Pres.Views.Home;

public partial class HomePage : ContentPage
{
	public HomePage(IHomePageVm viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
    }
}