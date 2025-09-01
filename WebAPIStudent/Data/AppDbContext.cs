using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;//needed for identity
using Microsoft.EntityFrameworkCore;

namespace WebAPIStudent.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected AppDbContext()
        {
        }

      
      
    }
}
