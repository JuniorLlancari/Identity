using Identity.Domain.Productos;
using Identity.Infraestructure.Configuration.Application;

namespace Identity.Infraestructure.Repositories;

internal sealed class ProductRepository : Repository<Product> ,IProductRepository
{
    public ProductRepository(ApplicationDbContext dbContext) : base(dbContext)
    {

    }
}

