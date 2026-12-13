using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class Mini_SchoolContext(DbContextOptions<Mini_SchoolContext> options) : IdentityDbContext<Mini_School.Data.ApplicationUser>(options)
{
}
