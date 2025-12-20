using SocialBoater.Pres.ViewModels.Settings.Interfaces;

namespace SocialBoater.Pres.Views.Settings;

public partial class SettingsPage : ContentPage
{
	public SettingsPage(ISettingsPageVm viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
    }
}