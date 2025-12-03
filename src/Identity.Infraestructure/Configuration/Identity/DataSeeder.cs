using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Infraestructure.Configuration.Identity
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var roles = new[] { "Admin", "Operator", "Supervisor" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var defaultUser = "admin@gmail.com";
            var existingUser = await userManager.FindByEmailAsync(defaultUser);
            if (existingUser is null)
            {
                var user = new ApplicationUser
                {
                    UserName = defaultUser,
                    Email = defaultUser,
                    EmailConfirmed = true,
                    FullName = "Administrador de sistema",
                    FirstName = "Junior",
                    LastName = "Doe"
                };
                var result = await userManager.CreateAsync(user, "Password2025$");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }


            var supervisor = "supervisor@gmail.com";
            var existingUserSup = await userManager.FindByEmailAsync(supervisor);
            if (existingUserSup is null)
            {
                var user = new ApplicationUser
                {
                    UserName = defaultUser,
                    Email = defaultUser,
                    EmailConfirmed = true,
                    FullName = "Supervisor de sistema",
                    FirstName = "Jhon",
                    LastName = "Doe"
                };
                var result = await userManager.CreateAsync(user, "Password2025$");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Supervisor");
                }
            }


            var useroperator = "operator@gmail.com";
            var existingUserOpe = await userManager.FindByEmailAsync(useroperator);
            if (existingUserOpe is null)
            {
                var user = new ApplicationUser
                {
                    UserName = defaultUser,
                    Email = defaultUser,
                    EmailConfirmed = true,
                    FullName = "Operador de sistema",
                    FirstName = "Julmer",
                    LastName = "Doe"
                };
                var result = await userManager.CreateAsync(user, "Password2025$");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Operator");
                }
            }



        }
    }
}
