using SocialBoater.Pres.Common.ServiceHelper;
using SocialBoater.Pres.ViewModels.Login.Interfaces;

namespace SocialBoater.Pres.Views.Login;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
        BindingContext = ServiceHelper.GetService<ILoginPageVm>();
    }
}