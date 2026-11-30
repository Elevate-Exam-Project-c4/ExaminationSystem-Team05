using exam_system.Domain.Constants;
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
}