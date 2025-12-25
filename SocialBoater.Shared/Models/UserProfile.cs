using System.ComponentModel.DataAnnotations;

namespace SocialBoater.Shared.Models
{
    public class UserProfile
    {
        [Key]
        public string OID { get; set; }

        public string Name { get; set; }

        public DateTime Birthday { get; set; }

        public string Email { get; set; }


    }
}
