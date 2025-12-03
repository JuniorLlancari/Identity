using Identity.WebUi.Models;
using Identity.WebUi.Modules.Productos.Models;
using Identity.WebUi.Modules.Usuario.Models;
using Identity.WebUi.Proxy.Implementation;
using System.Reflection;

namespace Identity.WebUi.Modules.Productos.Services
{
    public class ProductService : RestBase, IProductService
    {
        public ProductService( HttpClient httpClient) : base("api/product", httpClient)
        {

        }

        public async Task<Result<bool>> CrearProducto(ProductDto Producto)
        {
            return await SendAsync<ProductDto, Result<bool>>(
            Producto,
            HttpMethod.Post,
            "");
        }

        public async Task<Result<bool>> EditarProducto(ProductDto model)
        {
            return await SendAsync<ProductDto, Result<bool>>(
                model,
                HttpMethod.Put,
                $"{model.Id}"
            );
        }

        public async Task<Result<bool>> EliminarProducto(Guid ProductoId)
        {
            return await SendAsync<Guid, Result<bool>>(
                ProductoId,
                HttpMethod.Delete,
                $"{ProductoId}"
            ); 
        }

        public async Task<Result<List<ProductDto>>> ListarProductos()
        {
            return await SendAsync<Result<List<ProductDto>>>("");
        }

        public async Task<Result<ProductDto>> ObtenerProductoPorId(Guid ProductoId)
        {
            return await SendAsync<Result<ProductDto?>>($"{ProductoId}");
        }
    }

}
