using Identity.Domain.Abstracciones;
using Identity.Domain.Productos;
using MediatR;

namespace Identity.Application.Productos.Commands
{
    public class DeleteProductCommandRequest : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }
    public class DeleteProductCommandHandler
        : IRequestHandler<DeleteProductCommandRequest, Result<bool>>
    {
        private readonly IProductRepository _productRepository;

        public DeleteProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<bool>> Handle(DeleteProductCommandRequest request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.ObtenerPorIdAsync(request.Id, cancellationToken);

            if (product is null)
                return Result.Error(false,"El producto no existe.");

            _productRepository.Eliminar(product);

            return Result.Success(true);
        }
    }

}
