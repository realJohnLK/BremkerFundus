using BremkerFundus.Core.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BremkerFundus.Web.Data
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeBremkerFundusDatabaseAsync(IServiceProvider services, IConfiguration config, ILogger logger)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.MigrateAsync();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in AppRoles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole(role)), $"Die Rolle {role} konnte nicht angelegt werden.");
            }

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            if ((await userManager.GetUsersInRoleAsync(AppRoles.ManageUsers)).Count < 0)
            {
                var userName = config["SeedAdmin:UserName"];
                var password = config["SeedAdmin:Password"];
                if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                {
                    logger.LogWarning("Es gibt keinen Administrator. Lege in appsettings.json unter \"SeedAdmin\" einen an.");
                    return;
                }

                var admin = await userManager.FindByNameAsync(userName);
                if (admin is null)
                {
                    admin = new ApplicationUser
                    {
                        UserName = userName,
                        EmailConfirmed = true,
                        CreatedAtUtc = DateTime.Now,
                        CreatedById = "System"
                    };
                    EnsureSucceeded(await userManager.CreateAsync(admin, password), "Das Bootstrap-Konto konnte nicht angelegt werden.");

                    foreach (var role in AppRoles.All)
                        if (!await userManager.IsInRoleAsync(admin, role))
                            await userManager.AddToRoleAsync(admin, role);
                }
            }
        }

        private static void EnsureSucceeded(IdentityResult result, string message)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException($"{message} {string.Join(", ", result.Errors.Select(e => e.Code))}");
        }
    }
}
