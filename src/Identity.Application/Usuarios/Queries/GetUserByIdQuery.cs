using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Domain.Abstracciones;
using MediatR;

namespace Identity.Application.Usuarios.Queries
{
    public class GetUserByIdQuery : IRequest<Result<UserDto?>>
    {
        public string Id { get; set; }

        public GetUserByIdQuery(string id)
        {
            Id = id;
        }
    }

    internal class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto?>>
    {
        private readonly IUserService _userService;
        private readonly IRoleService _rolService;

        public GetUserByIdQueryHandler(IUserService userService, IRoleService rolService)
        {
            _userService = userService;
            _rolService = rolService;
        }

        public async Task<Result<UserDto?>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userService.GetUserByIdAsync(request.Id);

            user.Roles = await _rolService.GetRolesByUserIdAsync(request.Id);

            if (user == null)
                return Result.Error<UserDto?>(null, "El usuario no existe");

            return Result.Success(user);
        }
    }
}
