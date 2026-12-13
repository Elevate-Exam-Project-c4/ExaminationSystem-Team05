using exam_system.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.TokenService;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Login.Handlers;

public class CreateLoginSessionCommandHandler(
    UserManager<ApplicationUser> userManager,
    IUnitOfWork unitOfWork,
    IJwtService jwtService,
    IRefreshTokenService refreshTokenService,
    IOptions<JwtSettings> jwtSettings,
    ILogger<CreateLoginSessionCommandHandler> logger)
    : IRequestHandler<CreateLoginSessionCommand, RequestResponse<LoginResult>>
{
    private const string InvalidCredentials = "Invalid email or password";

    public async Task<RequestResponse<LoginResult>> Handle(CreateLoginSessionCommand request, CancellationToken ct)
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

        var role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        if (role is null)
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

        var refresh = await refreshTokenService.CreateAsync(user.Id, ct);
        var accessToken = jwtService.GenerateAccessToken(user, role);

        var response = new LoginResponse(
            accessToken.Token,
            new UserInfoDto(user.Id, user.Email!, user.FullName, role),
            jwtSettings.Value.AccessTokenMinutes * 60);

        return RequestResponse<LoginResult>.Ok(
            new LoginResult(response, refresh.Token, refresh.ExpiresAt));
    }

    private static RequestResponse<LoginResult> Fail(int status, string message) =>
    RequestResponse<LoginResult>.Fail(status, new Dictionary<string, string[]>
    {
        ["credentials"] = [message]
    });
}