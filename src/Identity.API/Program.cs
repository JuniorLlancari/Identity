using Identity.Application.Usuarios.Queries;
using Identity.Infraestructure;
using Identity.Infraestructure.Configuration.Identity;
using System.Text.Json;

namespace Identity.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddInfraestructure(builder.Configuration);




            builder.Services.AddCors(config =>
            {
                config
                    .AddPolicy("corsConfiguration", c =>
                        c.WithOrigins("https://localhost:5041")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials());
                    //.WithExposedHeaders("Content-Type"));
                    });

            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(GetUserCommandQueryHandler).Assembly);
            });

            var app = builder.Build();

            app.UseCookiePolicy(new CookiePolicyOptions
            {
                MinimumSameSitePolicy = SameSiteMode.Lax
            });


            app.UseIdentityServer();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();      
                app.UseSwagger();
                app.UseSwaggerUI();
            }



            app.UseHttpsRedirection();
            app.UseCors("corsConfiguration");
            app.UseRouting();
    
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            using(var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                await DataSeeder.SeedAsync(services);
            }

            app.Run();
        }
    }
}
