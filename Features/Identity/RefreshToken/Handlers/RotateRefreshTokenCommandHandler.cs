using exam_system.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.TokenService;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.RefreshToken.Handlers;

public class RotateRefreshTokenCommandHandler(
    IGenericRepository<RefreshTokenEntity> repository,
    UserManager<ApplicationUser> userManager,
    IJwtService jwtService,
    IRefreshTokenService tokenService,
    ILogger<RotateRefreshTokenCommandHandler> logger)
    : IRequestHandler<RotateRefreshTokenCommand, RequestResponse<RotatedTokensResult>>
{
    public async Task<RequestResponse<RotatedTokensResult>> Handle(RotateRefreshTokenCommand request, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var affectedRows = await repository.GetAll()
            .Where(rt => rt.Id == request.TokenId
                      && rt.UserId == request.UserId
                      && !rt.IsDeleted
                      && !rt.IsUsed
                      && !rt.IsRevoked
                      && rt.ExpiresAt > now)
            .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.IsUsed, true), ct);

        if (affectedRows == 0)
            return RefreshTokenErrors.Unauthorized<RotatedTokensResult>();

        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null || user.IsDeleted || !user.EmailConfirmed ||
            user.AccountStatus != AccountStatus.Active)
        {
            return RefreshTokenErrors.Unauthorized<RotatedTokensResult>();
        }

        var role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        if (role is null)
            return RefreshTokenErrors.Unauthorized<RotatedTokensResult>();

        user.LastActivityAt = DateTime.UtcNow;

        var update = await userManager.UpdateAsync(user);
        if (!update.Succeeded)
        {
            if (update.IsConcurrencyFailure())
                return RefreshTokenErrors.Conflict<RotatedTokensResult>();

            logger.LogError(
                "Could not update activity for account {UserId} during refresh. Identity error codes: {Codes}",
                user.Id, string.Join(", ", update.Errors.Select(e => e.Code)));
            return RefreshTokenErrors.ServerError<RotatedTokensResult>();
        }

        var accessToken = jwtService.GenerateAccessToken(user.Id, user.Email!, user.FullName, role);
        var newRefreshToken = await tokenService.CreateAsync(user.Id, ct);

        return RequestResponse<RotatedTokensResult>.Ok(new RotatedTokensResult(
            accessToken.Token,
            accessToken.ExpiresAt,
            newRefreshToken.Token,
            newRefreshToken.ExpiresAt));
    }
}