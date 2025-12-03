using Identity.Application.DTOs;
using Identity.Domain.Abstracciones;
using Identity.Domain.Productos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Identity.Application.Productos.Queries
{
    public class GetProductByIdQueryRequest : IRequest<Result<ProductDto>>
    {
        public Guid Id { get; set; }
    }


    public class GetProductByIdQueryHandler
        : IRequestHandler<GetProductByIdQueryRequest, Result<ProductDto>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<ProductDto>> Handle(GetProductByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.ObtenerPorIdAsync(request.Id, cancellationToken);

            if (product is null)
                return Result.Error<ProductDto>(null,"El producto no existe.");

            var productDto = new ProductDto
            {
                Id = product.Id,
                ProductName = product.ProductName,
                Precio = product.Precio,
                Stock = product.Stock
            };

            return Result.Success(productDto);
        }
    }
}
