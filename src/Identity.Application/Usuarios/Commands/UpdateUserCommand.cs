using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Domain.Abstracciones;
using MediatR;

namespace Identity.Application.Usuarios.Commands
{
    public class UpdateUserCommand : IRequest<Result<bool>>
    {
        public string Id { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public List<RoleDto>? Roles { get; set; }

    }

    internal class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<bool>>
    {
        private readonly IUserService _userService;

        public UpdateUserCommandHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result<bool>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var existsUser = await _userService.GetUserByIdAsync(request.Id);

            if (existsUser == null)
            {
                return Result.Error(false, "El usuario no existe");
            }

            // 1️⃣ Actualizar datos del usuario
            var dto = new UserUpdateDto(
                request.Id,
                request.Username,
                request.FirstName,
                request.LastName,
                request.FullName
            );

            var updated = await _userService.UpdateUserAsync(dto);

            if (!updated)
                return Result.Error(false, "No se pudo actualizar los datos del usuario");

            // 2️⃣ Actualizar Roles
            if (request.Roles != null)
            {
                var roleNames = request.Roles.Select(r => r.Name).ToList();

                var rolesUpdated = await _userService.UpdateUserRolesAsync(request.Id, roleNames);

                if (!rolesUpdated)
                    return Result.Error(false, "El usuario fue actualizado, pero no se pudieron actualizar los roles");
            }

            return Result.Success(true);
        }


    }
}
