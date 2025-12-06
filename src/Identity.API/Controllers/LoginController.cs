using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using Duende.IdentityServer.Stores;
using Duende.IdentityServer.Validation;
using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Infraestructure.Configuration.Identity;
using Identity.Infraestructure.Configuration.IdentityServer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;

namespace Identity.API.Controllers
{
	[AllowAnonymous]
	[Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        public class TokenResponseDto
        {
            public string AccessToken { get; set; }
            public int ExpiresIn { get; set; }
            public string TokenType { get; set; }
        }

        public IAuthService _authservice { get; }
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IClientStore _clientStore;

        public LoginController(IAuthService authservice, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService, IClientStore clientStore)
        {
            _authservice = authservice;
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _clientStore = clientStore;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            return  Ok(await _authservice.LoginAsync(request.Username, request.Password));           
        }



        [HttpGet("externo")]
        public async Task<IActionResult> LoginExterno(string provider, string? returnUrl = null)
        {       
            var redirect = Url.Action("LoginExternoCallback", "Login", new { returnUrl }); 
            var propiedades = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirect);
            return Challenge(propiedades, provider);
        }

        [HttpGet("externo-callback")]
        public async Task<IActionResult> LoginExternoCallback(string? returnUrl = "https://localhost:5041/roles/listar")
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {              
                return Redirect($"https://localhost:5041/login-error?mensaje=info");
            }

            var resultado = await _signInManager.ExternalLoginSignInAsync(
                    info.LoginProvider,
                    info.ProviderKey,
                    isPersistent: false
            );

            if (resultado.Succeeded)
            {
                var email2 = info.Principal.FindFirstValue(ClaimTypes.Email);

                var usuario2 = await _userManager.FindByEmailAsync(email2);
                await _signInManager.SignInAsync(usuario2, false);

                var token = await GenerateToken(usuario2,"google");
                return Redirect($"https://localhost:5041/login-ok?token={token.AccessToken}");
            }

            // Si es un nuevo usuario, intenta obtener su email del proveedor externo
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            if (email == null)
            {
                return Redirect($"https://localhost:5041/login-error?mensaje=Nosepudoobtenerelemail");
            }

            // Si el usuario no existe, prepara un modelo para confirmar y crear la cuenta
            var mconfirmar = new ConfirmarAccesoExternoViewModel
            {
                Email = email,
                ReturnUrl = returnUrl
            };

            //return View("ConfirmarAccesoExterno", modelo);
            //paso 2


            // Obtener info externa
            var info2 = await _signInManager.GetExternalLoginInfoAsync();
            if (info2 == null)
            {
                return Redirect($"https://localhost:5041/login-error?mensaje=infoexterna");
            }

            var usuario = new ApplicationUser
            {
                UserName = mconfirmar.Email,
                Email = mconfirmar.Email,
                EmailConfirmed = true
            };
            var rolesDefault = new List<string>(){ "admin"};
            var crear = await _userManager.CreateAsync(usuario);
            var resultrol = await _userManager.AddToRolesAsync(usuario, rolesDefault);

            if (!crear.Succeeded)
            {
                foreach (var error in crear.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return Redirect($"https://localhost:5041/login-error?mensaje=ErrorsAddRoles");
            }


            var resultadoconfirmar = await _userManager.AddLoginAsync(usuario, info);
            if (!resultadoconfirmar.Succeeded)
            {
                foreach (var error in resultadoconfirmar.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return Redirect($"https://localhost:5041/login-error?mensaje=ErrorsAddLogin");
            }

            await _signInManager.SignInAsync(usuario, isPersistent: false);



            var email3 = info.Principal.FindFirstValue(ClaimTypes.Email);

            var usuario3 = await _userManager.FindByEmailAsync(email3);
           

            var token2 = await GenerateToken(usuario3, "google");
            return Redirect($"https://localhost:5041/login-ok?token={token2.AccessToken}");



        }

        public async Task<TokenResponseDto> GenerateToken(ApplicationUser user, string provider)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var externalUserId = user.Id;
            var externalEmail = user.Email ?? "";
            var externalName = user.FullName ?? user.UserName ?? provider + "-user";

            var claims = new List<Claim>
            {
                new Claim(JwtClaimTypes.Subject, externalUserId),     
                new Claim(JwtClaimTypes.Name, externalName),          
                new Claim(JwtClaimTypes.Email, externalEmail),    
                new Claim(JwtClaimTypes.IdentityProvider, provider),  
            };


            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(JwtClaimTypes.Role, role));      
            }


            var userClaims = await _userManager.GetClaimsAsync(user);
            claims.AddRange(userClaims);

            var client = await _clientStore.FindEnabledClientByIdAsync("cliente01");
            if (client == null)
                throw new Exception("Client not found");

            var token = new Token
            {
                Issuer = "https://localhost:5051",
                Lifetime = client.AccessTokenLifetime,
                Claims = claims,
                ClientId = client.ClientId,
                AccessTokenType = AccessTokenType.Jwt,
                CreationTime = DateTime.UtcNow,
                Audiences = { "api1" }   
            };

            token.Claims.Add(new Claim("scope", "api1"));
            token.Claims.Add(new Claim("scope", "openid"));
            token.Claims.Add(new Claim("scope", "profile"));
            token.Claims.Add(new Claim("scope", "email"));
            token.Claims.Add(new Claim("scope", "roles"));

            token.Claims.Add(new Claim("amr", "external"));

            token.Claims.Add(new Claim("auth_time", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()));

            token.Claims.Add(new Claim(JwtClaimTypes.JwtId, Guid.NewGuid().ToString("N")));

            var accessToken = await _tokenService.CreateSecurityTokenAsync(token);

            return new TokenResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = token.Lifetime,
                TokenType = "Bearer"
            };
        }

        public async Task<TokenResponseDto> GenerateTokenOLD(ApplicationUser user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = roles.Select(r => new Claim("role", r));
            var allClaims = userClaims.Concat(roleClaims).ToList();

            var principal = new ClaimsPrincipal(
                new ClaimsIdentity(allClaims, IdentityServerConstants.LocalIdentityProvider)
            );

            var resources = new Resources(
                identityResources: ResourceConfig.IdentityResources,
                apiResources: new ApiResource[]
                {
                    new ApiResource("api1_resource", "Identity API")
                    {
                        Scopes = { "api1" },
                        UserClaims = { "role", "email", "name" }
                    }
                },
                apiScopes: ResourceConfig.ApiScope
            );

            var validatedResources = new ResourceValidationResult(resources);

            var validatedRequest = new ValidatedRequest
            {
                ClientId = "Cliente02",
                Subject = principal,
                ValidatedResources = validatedResources
            };

            var tokenRequest = new TokenCreationRequest
            {
                Subject = principal,
                ValidatedRequest = validatedRequest
            };

            var token = await _tokenService.CreateAccessTokenAsync(tokenRequest);
            var jwt = await _tokenService.CreateSecurityTokenAsync(token);

            return new TokenResponseDto
            {
                AccessToken = jwt,
                ExpiresIn = token.Lifetime,
                TokenType = "Bearer"
            };
        }

    }
}
