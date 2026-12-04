using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Login.Handlers;

public class CheckCredentialsQueryHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<CheckCredentialsQuery, RequestResponse<CredentialCheckResult>>
{
    public async Task<RequestResponse<CredentialCheckResult>> Handle(
        CheckCredentialsQuery request, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || user.IsDeleted)
            return RequestResponse<CredentialCheckResult>.Ok(new(null, false, false));

        var isLocked = user.LockoutEnd is not null && user.LockoutEnd > DateTimeOffset.UtcNow;
        var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);

        // return the security stamp only if the password is valid,
        // otherwise return null to avoid exposing it
        var verifiedStamp = passwordValid ? (user.SecurityStamp ?? string.Empty) : null;

        return RequestResponse<CredentialCheckResult>.Ok(
            new(user.Id, passwordValid, isLocked, verifiedStamp));
    }
}