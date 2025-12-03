using Identity.WebUi.Models;
using Identity.WebUi.Modules.Usuario.Models;
using Identity.WebUi.Proxy.Implementation;

namespace Identity.WebUi.Modules.Usuario.Services
{
    public class UserService : RestBase, IUserService
    {
        public UserService(HttpClient httpClient)
            : base("api/user", httpClient)
        {
        }

        // CREATE
        public async Task<Result<bool>> CreateUserAsync(UserDto userDto)
        {
            return await SendAsync<UserDto, Result<bool>>(
                userDto,
                HttpMethod.Post,
                ""
            );
        }

        // READ ALL
        public async Task<Result<List<UserDto>>> GetUsers()
        {
            return await SendAsync<Result<List<UserDto>>>("");
        }

        // READ BY ID
        public async Task<Result<UserDto?>> GetUserByIdAsync(string id)
        {
            return await SendAsync<Result<UserDto?>>($"{id}");
        }

        // UPDATE
        public async Task<Result<bool>> UpdateUserAsync(UserDto dto)
        {
            return await SendAsync<UserDto, Result<bool>>(
                dto,
                HttpMethod.Put,
                $"{dto.Id}"
            );
        }

        // DELETE
        public async Task<Result<bool>> DeleteUserAsync(string id)
        {
            return await SendAsync< string, Result<bool>>(
                id,
                HttpMethod.Delete,
                $"{id}"
            );
        }

        // VALIDATE: EXISTS USER
        public async Task<Result<bool>> ExistsUserAsync(string username)
        {
            return await SendAsync<Result<bool>>($"exists/{username}");
        }

        // VALIDATE: CHECK PASSWORD
        public async Task<Result<bool>> CheckPasswordAsync(string username, string password)
        {
            var body = new { username, password };

            return await SendAsync<object, Result<bool>>(
                body,
                HttpMethod.Post,
                "checkpassword"
            );
        }
    }
}
