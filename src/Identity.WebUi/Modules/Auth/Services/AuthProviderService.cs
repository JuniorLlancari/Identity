using Blazored.SessionStorage;
using Identity.WebUi.Modules.Auth.Models;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Identity.WebUi.Modules.Auth.Services;

public class AuthProviderService : AuthenticationStateProvider
{
    private readonly HttpClient _httpClient;
    private readonly ISessionStorageService _sessionStorageService;
    private readonly ClaimsPrincipal _anonimo = new ClaimsPrincipal(new ClaimsIdentity());

    public AuthProviderService(HttpClient httpClient, ISessionStorageService sessionStorageService)
    {
        _httpClient = httpClient;
        _sessionStorageService = sessionStorageService;
    }


    public async Task Autenticar(LoginDtoResponse? response)
    {
        ClaimsPrincipal claimsPrincipal;

        if (response is not null)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", response.AccessToken);

            var jwt = ParseToken(response.AccessToken);

            var identity = new ClaimsIdentity(
                jwt.Claims.Select(c =>
                    c.Type == "role"
                    ? new Claim(ClaimTypes.Role, c.Value)
                    : c),
                "JWT"
            );

            claimsPrincipal = new ClaimsPrincipal(identity);

            await _sessionStorageService.SetItemAsync("sesion", response);
        }
        else
        {
            claimsPrincipal = _anonimo;
            await _sessionStorageService.RemoveItemAsync("sesion");
        }

        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(claimsPrincipal))
        );
    }


    private JwtSecurityToken ParseToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        return handler.ReadJwtToken(token);
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var sesionUsuario = await _sessionStorageService.GetItemAsync<LoginDtoResponse>("sesion");
        if (sesionUsuario is null)
        {
            return await Task.FromResult(new AuthenticationState(_anonimo));
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", sesionUsuario.AccessToken);

        var jwt = ParseToken(sesionUsuario.AccessToken);


        var identity = new ClaimsIdentity(
            jwt.Claims.Select(c =>
                c.Type switch
                {
                    "role" => new Claim(ClaimTypes.Role, c.Value),
                    "email" => new Claim(ClaimTypes.Email, c.Value),
                    "name" => new Claim(ClaimTypes.Name, c.Value),
                    _ => c
                }),
            authenticationType: "JWT"
        );

        var claimsPrincipal = new ClaimsPrincipal(identity);

        return await Task.FromResult(new AuthenticationState(claimsPrincipal));
    }

}