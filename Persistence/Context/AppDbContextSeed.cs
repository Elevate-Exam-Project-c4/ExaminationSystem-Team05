using exam_system.Common.Enums;
using exam_system.Domain.Constants;
using exam_system.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Persistence.Context;

public static class AppDbContextSeed
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var roleName in new[] { AppRoles.Student, AppRoles.Admin })
        {
            if (await roleManager.RoleExistsAsync(roleName)) continue;
            var result = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));

            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"Failed to seed role '{roleName}': " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    // seed admin 
        public static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration config)
    {
        var email = config["AdminSeed:Email"];
        var password = config["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("AdminSeed credentials are missing.");

        if (await userManager.FindByEmailAsync(email) is not null) return;

        var admin = new ApplicationUser
        {
            UserName = email,
            FullName = "Admin User",
            Email = email,
            EmailConfirmed = true,
            AccountStatus = AccountStatus.Active
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                "Failed to seed admin: " +
                string.Join(", ", result.Errors.Select(e => e.Description)));

        var roleResult = await userManager.AddToRoleAsync(admin, AppRoles.Admin);
        if (!roleResult.Succeeded)
            throw new InvalidOperationException(
                "Failed to assign Admin role: " +
                string.Join(", ", roleResult.Errors.Select(e => e.Description)));
    }
}