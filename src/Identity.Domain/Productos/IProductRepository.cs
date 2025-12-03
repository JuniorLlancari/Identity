using Identity.Domain.Abstracciones;
using System.Linq.Expressions;

namespace Identity.Domain.Productos
{
    public interface IProductRepository
    {
        Task<Product?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task AgregarAsync(Product entidad);

        Task<ICollection<Product>> ListarAsync(
            Expression<Func<Product, bool>> predicado, bool tracking = false, string? relaciones = null);

        void Eliminar(Product entity);

        void Actualizar(Product entity);

    }
}
