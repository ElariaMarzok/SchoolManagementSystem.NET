using Microsoft.AspNetCore.Identity;

namespace Mini_School.Data
   
{
    public class ApplicationUser : IdentityUser
    {
        public string FName { get; set; }
        public string LName { get; set; }
    }
}
