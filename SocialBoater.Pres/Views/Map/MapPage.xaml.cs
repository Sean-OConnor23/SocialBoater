using SocialBoater.Pres.ViewModels.Map.Interfaces;

namespace SocialBoater.Pres.Views.Map;

public partial class MapPage : ContentPage
{
	public MapPage(IMapPageVm viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
//Need this to be able to run Windows Machine and work on other things
#if IOS || ANDROID
		var map = new Microsoft.Maui.Controls.Maps.Map()
		{
            IsShowingUser = true
        };
		PlatformSpecificLayout.Add(map);
#endif

    }
}