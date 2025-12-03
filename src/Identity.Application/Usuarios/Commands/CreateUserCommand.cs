using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Domain.Abstracciones;
using MediatR;

namespace Identity.Application.Usuarios.Commands
{
    public class CreateUserCommandRequest : IRequest<Result<bool>>
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public List<RoleDto> Roles { get; set; }

    }


    internal class CreateUserCommandHandler : IRequestHandler<CreateUserCommandRequest, Result<bool>>
    {
        private readonly IUserService _userService;

        public CreateUserCommandHandler(IUserService userService)
        {
            _userService = userService;
        }


        public async Task<Result<bool>> Handle(CreateUserCommandRequest request, CancellationToken cancellationToken)
        {
            var existsUser = await _userService.ExistsUserAsync(request.Username);

            if (existsUser)
                return Result.Error(false, "Usuario ya existe!");

            var userDto = new UserCreateDto(
                request.Username,
                request.Password,
                request.FirstName,
                request.LastName,
                request.FullName
            );

            var idUser = await _userService.CreateUserAsync(userDto);

            if (idUser is null)
                return Result.Error(false, "Ocurrió un error al registrar el usuario!");

            // ⬇⬇ Nuevo: Asignación de roles ⬇⬇
            var rolesToAssign = request.Roles.Select(r => r.Name).ToList();

            var assigned = await _userService.AssignRolesToUserAsync(idUser, rolesToAssign);

            if (!assigned)
                return Result.Error(false, "El usuario se creó pero no se pudieron asignar los roles.");

            return Result.Success(true);
        }
    }
}
