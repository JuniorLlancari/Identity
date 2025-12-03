using Identity.Application.DTOs;

namespace Identity.Application.Contracts
{
    public interface IUserService
    {
        Task<string?> CreateUserAsync(UserCreateDto userDto);

        Task<List<UserDto>> GetUsers();

        Task<UserDto?> GetUserByIdAsync(string id);

        Task<bool> UpdateUserAsync(UserUpdateDto dto);

        Task<bool> DeleteUserAsync(string id);

        Task<bool> ExistsUserAsync(string username);
        Task<bool> AssignRolesToUserAsync(string userId, List<string> roles);
        Task<bool> UpdateUserRolesAsync(string userId, List<string> roles);
    }
}
