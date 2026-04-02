using Microsoft.AspNetCore.Identity;

namespace AspNetProject.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
