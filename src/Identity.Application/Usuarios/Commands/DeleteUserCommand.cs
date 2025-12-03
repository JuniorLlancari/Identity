using Identity.Application.Contracts;
using Identity.Domain.Abstracciones;
using MediatR;

namespace Identity.Application.Usuarios.Commands
{
    public class DeleteUserCommand : IRequest<Result<bool>>
    {
        public string Id { get; set; } = default!;
    }

    internal class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result<bool>>
    {
        private readonly IUserService _userService;

        public DeleteUserCommandHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result<bool>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var result = await _userService.DeleteUserAsync(request.Id);

            if (!result)
                return Result.Error(false, "No se pudo eliminar el usuario");

            return Result.Success(true);
        }
    }
}
