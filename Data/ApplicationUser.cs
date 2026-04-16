using Microsoft.AspNetCore.Identity;

namespace eHONO.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        //public string Id { get; set; }

        //public string UserName { get; set; }
        public string DisplayName { get; set; } = "";

        //public string NormalizedUserName { get; set; }

        //public string Email { get; set; }

        //public string NormalizedEmail { get; set; }

        //public bool EmailConfirmed { get; set; }

        //public string PasswordHash { get; set; }

        //public string PhoneNumber { get; set; }

        //public bool PhoneNumberConfirmed { get; set; }

        //public bool  TwoFactorEnabled { get; set; } = false;
    }

}
