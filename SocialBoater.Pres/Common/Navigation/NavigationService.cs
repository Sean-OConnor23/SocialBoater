
using SocialBoater.Pres.Common.Navigation.Interfaces;

namespace SocialBoater.Pres.Common.Navigation
{
    public class NavigationService : INavigationService
    {
        public async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }

        public async Task NavigateToAsync(string route, IDictionary<string, object>? parameters = null)
        {
            //If parameters is null, initialize it to an empty dictionary
            parameters ??= new Dictionary<string, object>();

            await Shell.Current.GoToAsync(route, parameters);
        }
    }
}
