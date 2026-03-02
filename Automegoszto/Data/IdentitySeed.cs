using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Automegoszto.Data;
public static class IdentitySeed
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();


        string[] roles = new[] { "User", "Admin" };


        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }


        var adminEmail = "admin@demo.local";

        var adminPassword = "Admin123!";


        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var create = await userManager.CreateAsync(admin, adminPassword);
            if (!create.Succeeded)
                throw new Exception(string.Join("; ", create.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
            await userManager.AddToRoleAsync(admin, "Admin");


        var userEmail = "user@demo.local";

        var userPassword = "User123!";


        var user = await userManager.FindByEmailAsync(userEmail);
        if (user is null)
        {
            user = new IdentityUser { UserName = userEmail, Email = userEmail, EmailConfirmed = true };
            var createUser = await userManager.CreateAsync(user, userPassword);
            if (!createUser.Succeeded)
                throw new Exception(string.Join("; ", createUser.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(user, "User"))
            await userManager.AddToRoleAsync(user, "User");
    }
}