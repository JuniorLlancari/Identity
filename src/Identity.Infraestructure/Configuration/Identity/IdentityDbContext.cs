using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infraestructure.Configuration.Identity
{
    public class IdentityDbContext: IdentityDbContext<ApplicationUser>
    {
        public IdentityDbContext()
        {
                
        }

        public IdentityDbContext(DbContextOptions<IdentityDbContext> options):base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasDefaultSchema("Security");
            builder.Entity<ApplicationUser>(e => e.ToTable("User"));
            builder.Entity<IdentityRole>(e => e.ToTable("Rol"));
            builder.Entity<IdentityUserRole<string>>(e => e.ToTable("UserRol"));
            builder.Entity<IdentityRoleClaim<string>>(e => e.ToTable("RolClaim"));
            builder.Entity<IdentityUserClaim<string>>(e => e.ToTable("UserClaim"));
            builder.Entity<IdentityUserToken<string>>(e => e.ToTable("UserToken"));
            builder.Entity<IdentityUserLogin<string>>(e => e.ToTable("UserLogin"));
        }

    }
}
