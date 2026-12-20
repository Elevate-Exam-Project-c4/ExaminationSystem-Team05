using exam_system.Common.Behaviors;
using exam_system.Common.Enums;
using exam_system.Domain.Constants;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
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
        IUnitOfWork unitOfWork, 
        UserManager<ApplicationUser> userManager,
        IConfiguration config)
    {
        var email = config["AdminSeed:Email"];

        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException(
                "The administrator email must be configured.");

        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            var roles = await userManager.GetRolesAsync(existingUser);

            var isValidAdmin =
                roles.Count == 1 &&
                roles.Contains(AppRoles.Admin) &&
                existingUser.EmailConfirmed &&
                existingUser.AccountStatus == AccountStatus.Active &&
                !existingUser.IsDeleted;

            if (!isValidAdmin)
                throw new InvalidOperationException(
                    "The configured administrator account exists " +
                    "but is not a valid active Admin.");

            return;
        }

        var password = config["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException(
                "Initial administrator provisioning requires a configured password.");

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            AccountStatus = AccountStatus.Active
        };

        var result = await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var createResult = await userManager.CreateAsync(admin, password);
            if (!createResult.Succeeded)
                return RequestResponse.Fail(
                    StatusCodes.Status400BadRequest,
                    new Dictionary<string, string[]>
                    {
                        ["AdminSeed"] = createResult.Errors
                            .Select(e => e.Description).ToArray()
                    });

            var roleResult = await userManager.AddToRoleAsync(admin, AppRoles.Admin);
            if (!roleResult.Succeeded)
                return RequestResponse.Fail(
                    StatusCodes.Status400BadRequest,
                    new Dictionary<string, string[]>
                    {
                        ["AdminRole"] = roleResult.Errors
                            .Select(e => e.Description).ToArray()
                    });

            return RequestResponse.Ok();
        });

        if (!result.Success)
        {
            var details = result.Errors is null
                ? "Unknown error."
                : string.Join(" | ", result.Errors.SelectMany(e => e.Value));

            throw new InvalidOperationException(
                "Failed to provision the administrator: " + details);
        }
    }
}