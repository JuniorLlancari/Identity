using Identity.WebUi.Models;
using Identity.WebUi.Modules.Usuario.Models;

namespace Identity.WebUi.Modules.Usuario.Services
{
    public interface IUserService
    {

        Task<Result<bool>> CreateUserAsync(UserDto userDto);
        Task<Result<List<UserDto>>> GetUsers();
        Task<Result<UserDto?>> GetUserByIdAsync(string id);
        Task<Result<bool>> UpdateUserAsync(UserDto dto);
        Task<Result<bool>> DeleteUserAsync(string id);
        Task<Result<bool>> ExistsUserAsync(string username);
        Task<Result<bool>> CheckPasswordAsync(string username, string password);
    }
}
