using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Domain.Abstracciones;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace Identity.Application.Auth
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfigurationSection _config;

        public AuthService(IHttpClientFactory factory, IConfiguration configuration)
        {
            _httpClient = factory.CreateClient("HttpClient");
            _config = configuration.GetSection("ConfigToken");
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(string username, string password)
        {
            var body = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "client_id",      _config["client_id"]! },
                { "client_secret",  _config["client_secret"]! },
                { "grant_type",     _config["grant_type"]! },
                { "username",       username },
                { "password",       password },
                { "scope",          _config["scope"]! }
            });

            var response = await _httpClient.PostAsync(_config["ApiUrl"]!, body);

            if (!response.IsSuccessStatusCode)
                return Result.Error<LoginResponseDto>(null,"Ha ocurrido un error al loguearse");

            var json = await response.Content.ReadAsStringAsync();
            var dataToken = JsonSerializer.Deserialize<ResponseTokenDto>(json)!;

            var loginresponse = new LoginResponseDto()
            {
                AccessToken = dataToken.AccessToken,
                ExpiresIn = dataToken.ExpiresIn,
                Scope = dataToken.Scope,
                TokenType = dataToken.TokenType
            };

            return Result.Success(loginresponse);
        }
    }

}
