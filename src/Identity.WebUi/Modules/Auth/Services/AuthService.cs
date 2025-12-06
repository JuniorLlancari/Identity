using Identity.WebUi.Models;
using Identity.WebUi.Modules.Auth.Models;
using Identity.WebUi.Modules.Usuario.Models;
using Identity.WebUi.Proxy.Implementation;

namespace Identity.WebUi.Modules.Auth.Services;
public class AuthService : RestBase, IAuthService
{

    public AuthService(HttpClient httpClient)
        : base("api/login", httpClient)
    {
    }

    public async Task<Result<LoginDtoResponse>> Login(LoginDtoRequest request)
    {
        return await SendAsync<LoginDtoRequest, Result<LoginDtoResponse>>(request, HttpMethod.Post, "");
    }

 
    public async Task<Result> LoginProveedor(string proveedor)
    {
        return await SendAsync<Result>("externo?provider=Google");
    }
    //public async Task<Result<LoginDtoResponse>> ConfirmarAccesoExterno(LoginDtoRequest request)
    //{
    //    return await SendAsync<LoginDtoRequest, Result<LoginDtoResponse>>(request, HttpMethod.Post, "confirmar-acceso-externo");
    //}

}
