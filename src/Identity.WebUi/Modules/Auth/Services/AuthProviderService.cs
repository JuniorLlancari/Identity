using Blazored.SessionStorage;
using Identity.WebUi.Modules.Auth.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Identity.WebUi.Modules.Auth.Services;

public class AuthProviderService : AuthenticationStateProvider
{
    private readonly HttpClient _httpClient;
    private readonly ISessionStorageService _sessionStorageService;
    private readonly ClaimsPrincipal _anonimo = new ClaimsPrincipal(new ClaimsIdentity());
    private const string TOKEN_KEY = "sesion-token";

    public AuthProviderService(HttpClient httpClient, ISessionStorageService sessionStorageService)
    {
        _httpClient = httpClient;
        _sessionStorageService = sessionStorageService;
    }


    public async Task Autenticar(string accessToken)
    {
        ClaimsPrincipal claimsPrincipal;

        if (accessToken is not null)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var jwt = ParseToken(accessToken);

            var identity = new ClaimsIdentity(
                jwt.Claims.Select(c =>
                    c.Type == "role"
                    ? new Claim(ClaimTypes.Role, c.Value)
                    : c),
                "JWT"
            );

            claimsPrincipal = new ClaimsPrincipal(identity);

            await _sessionStorageService.SetItemAsync(TOKEN_KEY, accessToken);
        }
        else
        {
            claimsPrincipal = _anonimo;
            await _sessionStorageService.RemoveItemAsync(TOKEN_KEY);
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
        var accessToken = await _sessionStorageService.GetItemAsync<string>(TOKEN_KEY);
        if (accessToken is null)
        {
            return await Task.FromResult(new AuthenticationState(_anonimo));
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        var jwt = ParseToken(accessToken);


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