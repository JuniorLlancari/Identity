using Identity.Domain.Abstracciones;
using Identity.Domain.Productos;
using MediatR;

namespace Identity.Application.Productos.Commands
{
    public class CreateProductCommandRequest : IRequest<Result<bool>>
    {
        public string ProductName { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

    }


    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommandRequest, Result<bool>>
    {
        private readonly IProductRepository _productRepository;
    

        public CreateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<bool>> Handle(CreateProductCommandRequest request, CancellationToken cancellationToken)
        {
            var product = Product.Create(request.ProductName, request.Precio, request.Stock);
            await _productRepository.AgregarAsync(product);

            return Result.Success(true);

        }
    }


}
