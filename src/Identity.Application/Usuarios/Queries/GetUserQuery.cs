using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Domain.Abstracciones;
using MediatR;

namespace Identity.Application.Usuarios.Queries
{
    public class GetUserQuery : IRequest<Result<List<UserDto>>>
    {

    }

    public class GetUserCommandQueryHandler : IRequestHandler<GetUserQuery, Result<List<UserDto>>>
    {
        private readonly IUserService _userService;
        private readonly IRoleService _rolService;

        public GetUserCommandQueryHandler(IUserService userService, IRoleService rolService)
        {
            _userService = userService;
            _rolService = rolService;
        }
        public async Task<Result<List<UserDto>>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var userDtos = await _userService.GetUsers();
            foreach (var user in userDtos)
            {
                user.Roles = await _rolService.GetRolesByUserIdAsync(user.Id);
            }

            return Result.Success(userDtos);
        }
    }



}
