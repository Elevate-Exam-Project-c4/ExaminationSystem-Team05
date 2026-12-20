using exam_system.Common.Enums;
using exam_system.Domain.Constants;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace exam_system.Features.Identity.Register.Handlers;

public class CreateStudentCommandHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<CreateStudentCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        CreateStudentCommand request, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            AccountStatus = AccountStatus.Pending,
            EmailConfirmed = false
        };

        IdentityResult created;
        try
        {
            // the password is hashed by Identity here
            created = await userManager.CreateAsync(user, request.Password);
        }
        catch (DbUpdateException ex) when (IsDuplicateEmailViolation(ex))
        {
            // two simultaneous registrations: the unique index rejected the second one
            return DuplicateEmail();
        }

        if (!created.Succeeded)
        {
            var duplicate = created.Errors.Any(e =>
                e.Code is "DuplicateEmail" or "DuplicateUserName");

            if (duplicate)
                return DuplicateEmail();

            return RequestResponse<Guid>.Fail(400, new Dictionary<string, string[]>
            {
                ["Registration"] = created.Errors.Select(e => e.Description).ToArray()
            });
        }

        var roleResult = await userManager.AddToRoleAsync(user, AppRoles.Student);
        if (!roleResult.Succeeded)
            throw new InvalidOperationException(
                "Failed to assign the Student role: " +
                string.Join(", ", roleResult.Errors.Select(e => e.Description)));

        return RequestResponse<Guid>.Ok(user.Id, 201);
    }

    private static RequestResponse<Guid> DuplicateEmail()
        => RequestResponse<Guid>.Fail(409, new Dictionary<string, string[]>
        {
            ["Email"] = ["Email already registered"]
        });

    private static bool IsDuplicateEmailViolation(DbUpdateException ex)
    => ex.InnerException is SqlException { Number: 2601 or 2627 } sql
       && (sql.Message.Contains("EmailIndex", StringComparison.OrdinalIgnoreCase)
           || sql.Message.Contains("UserNameIndex", StringComparison.OrdinalIgnoreCase));
}