using Identity.Infraestructure.Configuration.Application;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Identity.Infraestructure.Configuration.Identity
{
    public static class DataSeeder
    {

        public async static Task CreateDbIfNotExists(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var serviceProvider = scope.ServiceProvider;
            try
            {
                await SeedApplicationAsync(serviceProvider);
                await SeedIdentityAsync(serviceProvider);
            }
            catch (Exception ex)
            {
                var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");
                logger.LogError(ex, "An error occurred creating the DB.");
            }             
        }

        public static async Task SeedApplicationAsync(IServiceProvider serviceProvider)
        {
            var appDbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
            await appDbContext.Database.MigrateAsync();
        }

        public static async Task SeedIdentityAsync(IServiceProvider serviceProvider)
        {
            var identityDbContext = serviceProvider.GetRequiredService<IdentityDbContext>();
            await identityDbContext.Database.MigrateAsync();

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var roles = new[] { "Admin", "Operator", "Supervisor" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
         
            await CreateUserIfNotExists(userManager, "admin@gmail.com", "Admin", "Administrador de sistema", "Junior");
            await CreateUserIfNotExists(userManager, "supervisor@gmail.com", "Supervisor", "Supervisor de sistema", "Jhon");
            await CreateUserIfNotExists(userManager, "operator@gmail.com", "Operator", "Operador de sistema", "Julmer");

        }

        private static async Task CreateUserIfNotExists(UserManager<ApplicationUser> userManager, string email, string role, string fullName, string firstName)
        {
            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser is null)
            {
                var user = new ApplicationUser
                {
                    UserName = email, 
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName,
                    FirstName = firstName,
                    LastName = "Doe"
                };

                var result = await userManager.CreateAsync(user, "Password2025$");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }

    }
}
