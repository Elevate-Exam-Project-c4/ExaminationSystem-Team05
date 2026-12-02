using exam_system.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.Token;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Login.Handlers;

public class CreateLoginSessionCommandHandler(
    UserManager<ApplicationUser> userManager,
    AppDbContext db,
    IJwtService jwtService,
    IRefreshTokenService refreshTokenService,
    IOptions<JwtSettings> jwtSettings)
    : IRequestHandler<CreateLoginSessionCommand, RequestResponse<LoginResult>>
{


    public async Task<RequestResponse<LoginResult>> Handle(CreateLoginSessionCommand request, CancellationToken ct)
    {
        db.ChangeTracker.Clear();

        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null || user.IsDeleted)
            return Fail(401, "Invalid email or password");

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

            return Fail(409, "Could not complete login, please try again");
        }

        var refresh = await refreshTokenService.CreateAsync(user.Id); 
        var accessToken = jwtService.GenerateAccessToken(user, role);

        var response = new LoginResponse(
            accessToken,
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