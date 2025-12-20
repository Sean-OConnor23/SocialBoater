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
        Task<AuthenticationResult> SignInAsync();
        Task SignOutAsync();
    }
}
