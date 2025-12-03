using Identity.Domain.Productos;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infraestructure.Configuration.Application
{
    public class ApplicationDbContext : DbContext
    {
        public virtual DbSet<Product> Productos { get; set; }

        public ApplicationDbContext()
        {
            
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options  ) : base(options)
        {
                
        }
    }
}
