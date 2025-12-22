using CommunityToolkit.Mvvm.ComponentModel;
using SocialBoater.Pres.ViewModels.Settings.Interfaces;

namespace SocialBoater.Pres.ViewModels.Settings
{
    public partial class SettingsPageVm : ObservableObject, ISettingsPageVm
    {
        //Edit Profile
        //Profile Picture
        //Birthday
        //Email
        //Password


        //Dark/Light Mode Toggle

        //About/
        //Privacy Policy/ Data Deletion

        public string Title { get; set; }
        public string Icon { get; set; } // Path to icon
        public bool IsEnabled { get; set; } // For Switch/CheckBox
        public string Value { get; set; } // For Entry/Picker
    }
}
