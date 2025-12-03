using Identity.WebUi.Models;
using Identity.WebUi.Modules.Auth.Models;
using Identity.WebUi.Modules.Productos.Models;
using System.Reflection;

namespace Identity.WebUi.Modules.Productos.Services
{
    public interface IProductService
    {
        Task<Result<List<ProductDto>>> ListarProductos();
        Task<Result<ProductDto>> ObtenerProductoPorId(Guid ProductoId);
        Task<Result<bool>> CrearProducto(ProductDto Producto);
        Task<Result<bool>> EditarProducto(ProductDto model);
        Task<Result<bool>> EliminarProducto(Guid ProductoId);

     

    }
}
