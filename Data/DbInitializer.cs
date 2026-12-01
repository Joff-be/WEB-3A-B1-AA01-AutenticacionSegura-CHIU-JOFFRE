using AA01_AutenticacionSegura.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AA01_AutenticacionSegura.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        string[] roleNames = { "Cliente", "Administrador" };

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!roleResult.Succeeded)
                    throw new InvalidOperationException("No se pudo crear el rol " + roleName + ": " +
                        string.Join("; ", roleResult.Errors.Select(error => error.Description)));
            }
        }

        var adminEmail = config["AdminSeed:Email"];
        var adminPassword = config["AdminSeed:Password"];
        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            return;

        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = config["AdminSeed:Name"] ?? "Administrador",
                IsEnabled = true
            };

            var createResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!createResult.Succeeded)
                throw new InvalidOperationException("No se pudo crear administrador: " +
                    string.Join("; ", createResult.Errors.Select(error => error.Description)));
        }

        if (!await userManager.IsInRoleAsync(adminUser, "Administrador"))
        {
            var addRoleResult = await userManager.AddToRoleAsync(adminUser, "Administrador");
            if (!addRoleResult.Succeeded)
                throw new InvalidOperationException("No se pudo asignar el rol Administrador: " +
                    string.Join("; ", addRoleResult.Errors.Select(error => error.Description)));
        }
    }
}
