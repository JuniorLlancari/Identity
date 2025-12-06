using Duende.IdentityServer;
using Identity.Application.Auth;
using Identity.Application.Contracts;
using Identity.Domain.Productos;
using Identity.Infraestructure.Configuration.Application;
using Identity.Infraestructure.Configuration.Identity;
using Identity.Infraestructure.Configuration.IdentityServer;
using Identity.Infraestructure.Repositories;
using Identity.Infraestructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infraestructure
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddInfraestructure(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<IdentityDbContext>(opt => 
            {
                opt.UseNpgsql(configuration.GetConnectionString("IdentityDb"));
            });

            services.AddDbContext<ApplicationDbContext>(opt =>
            {
                opt.UseNpgsql(configuration.GetConnectionString("IdentityDb"));
            });

            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<IdentityDbContext>()
                .AddDefaultTokenProviders();




            services.AddAuthentication()
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
                {
                    o.Authority = configuration["ConfigToken:ApiUrlBase"];
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateAudience = false,
                    };
                    o.RequireHttpsMetadata = false;
                })
                .AddCookie(options =>
                {
                    options.Cookie.SameSite = SameSiteMode.None;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                })
                .AddGoogle(options =>
                {
                    options.ClientId = configuration["Authentication:Google:ClientId"]!;
                    options.ClientSecret = configuration["Authentication:Google:ClientSecret"]!;
                    options.CallbackPath = "/signin-google";
                    options.Scope.Add("openid");
                    options.Scope.Add("profile");
                    options.Scope.Add("email");
                    //options.AuthorizationEndpoint += "?prompt=select_account";
                });




            services.AddIdentityServer()
                .AddAspNetIdentity<ApplicationUser>()
                .AddProfileService<ProfileService>()   
                .AddInMemoryIdentityResources(ResourceConfig.IdentityResources)
                .AddInMemoryApiScopes(ResourceConfig.ApiScope)
                .AddInMemoryClients(ResourceConfig.Clients)
                .AddDeveloperSigningCredential();

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IProductRepository, ProductRepository>();

            services.AddHttpClient("HttpClient");
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }
    }
}
