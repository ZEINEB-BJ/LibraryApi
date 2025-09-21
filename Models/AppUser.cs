using Microsoft.AspNetCore.Identity;

namespace LibraryApi.Models
{
    public class AppUser : IdentityUser
    {
        
        public string FullName { get; set; } = string.Empty;
    }
}
