using Identity.Application.DTOs;
using Identity.Domain.Abstracciones;
using Identity.Domain.Productos;
using MediatR;

namespace Identity.Application.Productos.Queries
{
    public class GetProductRequest : IRequest<Result<List<ProductDto>>>
    {
 

    }

    public class GetProductCommandQuery : IRequestHandler<GetProductRequest, Result<List<ProductDto>>>
    {
        private readonly IProductRepository _productRepository;
        public GetProductCommandQuery(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<List<ProductDto>>> Handle(GetProductRequest request, CancellationToken cancellationToken)
        {
             var data = await _productRepository.ListarAsync(a => true, false, null);
            var dataresult =data.Select(p => new ProductDto
                {
                    Id = p.Id,
                    ProductName = p.ProductName,
                    Stock=p.Stock,
                    Precio=p.Precio
                    
                }).ToList();

            return Result.Success(dataresult);

        }
    }


}
