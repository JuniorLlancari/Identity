using Identity.Application.Auth;
using Identity.Application.Contracts;
using Identity.Domain.Productos;
using Identity.Infraestructure.Configuration.Application;
using Identity.Infraestructure.Configuration.Identity;
using Identity.Infraestructure.Configuration.IdentityServer;
using Identity.Infraestructure.Repositories;
using Identity.Infraestructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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


        

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                o.Authority = configuration["ConfigToken:ApiUrlBase"];
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false,
                };
                o.RequireHttpsMetadata = false;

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
