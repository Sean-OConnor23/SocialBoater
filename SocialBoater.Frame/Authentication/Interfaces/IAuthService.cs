using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialBoater.Frame.Authentication.Interfaces
{
    public interface IAuthService
    {
        HttpClient ClientUser { get; set; }
        Task Microsoft_SignInAsync();
        Task Google_SignInAsync();
        Task Facebook_SignInAsync();
        Task SignOutAsync();
    }
}
