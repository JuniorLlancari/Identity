using Identity.WebUi.Models;
using Identity.WebUi.Modules.Auth.Models;
using Identity.WebUi.Modules.Usuario.Models;

namespace Identity.WebUi.Modules.Auth.Services;

public interface IAuthService
{
    Task<Result<LoginDtoResponse>> Login(LoginDtoRequest request);
    Task<Result> LoginProveedor(string proveedor);
}