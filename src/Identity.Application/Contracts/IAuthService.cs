using Identity.Application.DTOs;
using Identity.Domain.Abstracciones;

namespace Identity.Application.Contracts
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(string username, string password);

    }
}
