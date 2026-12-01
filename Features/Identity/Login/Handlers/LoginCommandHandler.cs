using exam_system.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.Token;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Login.Handlers
{
    public class LoginCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        IRefreshTokenService refreshTokenService)
        : IRequestHandler<LoginCommand, RequestResponse<LoginResult>>
    {
        private const string InvalidCredentials = "Invalid email or password";

        public async Task<RequestResponse<LoginResult>> Handle(LoginCommand request, CancellationToken ct)
        {
            // 1) user must exist and not be soft-deleted (same generic error either way)
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null || user.IsDeleted)
                return Fail(401, InvalidCredentials);

            // 2) an expired lockout no longer blocks login (persisted by the next UpdateAsync)
            var now = DateTimeOffset.UtcNow;
            var isLocked = user.LockoutEnd is not null && user.LockoutEnd > now;
            if (user.LockoutEnd is not null && !isLocked)
            {
                user.LockoutEnd = null;
                user.AccessFailedCount = 0;
            }

            // 3) verify password (does not touch the failure counter)
            var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);

            if (!passwordValid)
            {
                // while locked: don't count more failures and don't reveal the lock to someone without valid credentials
                if (!isLocked)
                    await userManager.AccessFailedAsync(user); // +1, locks for 15 min after the 5th

                return Fail(401, InvalidCredentials);
            }

            // from here on credentials are valid, so it is safe to disclose account state
            if (isLocked)
                return Fail(423, "Account is locked due to too many failed attempts. Try again later.");

            if (!user.EmailConfirmed || user.AccountStatus != AccountStatus.Active)
                return Fail(403, "Email verification is required before you can log in");

            var role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
            if (role is null)
                return Fail(403, "No role is assigned to this account");

            // 4) success: reset counter, record activity
            user.AccessFailedCount = 0;
            user.LockoutEnd = null;
            user.LastActivityAt = DateTime.UtcNow;
            await userManager.UpdateAsync(user);

            var accessToken = jwtService.GenerateAccessToken(user, role);
            var refreshToken = await refreshTokenService.CreateAsync(user.Id, ct);

            var response = new LoginResponse(
                accessToken,
                new UserInfoDto(user.Id, user.Email!, user.FullName, role));

            return RequestResponse<LoginResult>.Ok(new LoginResult(response, refreshToken));
        }
        

                private static RequestResponse<LoginResult> Fail(int status, string message) =>
            RequestResponse<LoginResult>.Fail(status, new Dictionary<string, string[]>
            {
                ["credentials"] = [message]
            });
    }
}