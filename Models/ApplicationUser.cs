
using Microsoft.AspNetCore.Identity;

namespace Travel_Mate.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
