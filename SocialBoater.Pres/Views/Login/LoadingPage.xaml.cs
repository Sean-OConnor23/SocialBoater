using SocialBoater.Frame.Authentication.Interfaces;
using SocialBoater.Pres.Common.ServiceHelper;
using SocialBoater.Pres.ViewModels.Login.Interfaces;

namespace SocialBoater.Pres.Views.Login;

public partial class LoadingPage : ContentPage
{
    public LoadingPage()
	{
		InitializeComponent();
        
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var loadService = ServiceHelper.GetService<ILoadingPageVm>();
        await loadService.CheckLoginStateAsync();
        
    }
}