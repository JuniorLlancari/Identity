using Identity.Domain.Abstracciones;
using Identity.Domain.Productos;
using MediatR;

namespace Identity.Application.Productos.Commands
{
    public class UpdateProductCommandRequest : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
    public class UpdateProductCommandHandler
        : IRequestHandler<UpdateProductCommandRequest, Result<bool>>
    {
        private readonly IProductRepository _productRepository;

        public UpdateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<bool>> Handle(UpdateProductCommandRequest request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.ObtenerPorIdAsync(request.Id, cancellationToken);

            if (product is null)
                return Result.Error(false, "El producto no existe.");

            // Actualizar valores
            product.Update(request.ProductName, request.Precio, request.Stock);

            _productRepository.Actualizar(product);

            return Result.Success(true);
        }
    }


}
