using exam_system.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Shared;
<<<<<<< HEAD
=======
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.TokenService;
>>>>>>> origin/master
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Login.Handlers;

public class CreateLoginSessionCommandHandler(
    UserManager<ApplicationUser> userManager,
    IUnitOfWork unitOfWork,
    ILogger<CreateLoginSessionCommandHandler> logger)
    : IRequestHandler<CreateLoginSessionCommand, RequestResponse<bool>>
{
    private const string InvalidCredentials = "Invalid email or password";

    public async Task<RequestResponse<bool>> Handle(CreateLoginSessionCommand request, CancellationToken ct)
    {
        unitOfWork.ClearChangeTracker();

        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null || user.IsDeleted)
            return Fail(401, InvalidCredentials);

        // verify the security stamp to ensure the password has not changed since the last check
        if (!string.Equals(user.SecurityStamp, request.VerifiedSecurityStamp, StringComparison.Ordinal))
            return Fail(401, InvalidCredentials);

        if (user.LockoutEnd is not null && user.LockoutEnd > DateTimeOffset.UtcNow)
            return Fail(423, "Account is locked due to too many failed attempts. Try again later.");

        if (!user.EmailConfirmed || user.AccountStatus != AccountStatus.Active)
            return Fail(403, "Email verification is required before you can log in");

        // validation only: the role data itself is read later by GetLoginSessionDataQuery
        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Any())
            return Fail(403, "No role is assigned to this account");

        user.AccessFailedCount = 0;
        user.LockoutEnd = null;
        user.LastActivityAt = DateTime.UtcNow;

        var update = await userManager.UpdateAsync(user);
        if (!update.Succeeded)
        {
            if (update.IsConcurrencyFailure())
                return Fail(409, "Could not complete login, please try again");

            logger.LogError(
                "Could not update account {UserId} during login. Identity error codes: {Codes}",
                user.Id, string.Join(", ", update.Errors.Select(e => e.Code)));
            return Fail(500, "Could not complete login, please try again later");
        }

<<<<<<< HEAD
        return RequestResponse<bool>.Ok(true);
=======
        var refresh = await refreshTokenService.CreateAsync(user.Id, ct);
        var accessToken = jwtService.GenerateAccessToken(user, role);

        var response = new LoginResponse(
            accessToken.Token,
            new UserInfoDto(user.Id, user.Email!, user.FullName, role),
            jwtSettings.Value.AccessTokenMinutes * 60);

        return RequestResponse<LoginResult>.Ok(
            new LoginResult(response, refresh.Token, refresh.ExpiresAt));
>>>>>>> origin/master
    }

    private static RequestResponse<bool> Fail(int status, string message) =>
        RequestResponse<bool>.Fail(status, new Dictionary<string, string[]>
        {
            ["credentials"] = [message]
        });
}