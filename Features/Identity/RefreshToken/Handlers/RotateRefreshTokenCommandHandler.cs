using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.Token;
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
    IRefreshTokenService tokenService)
    : IRequestHandler<RotateRefreshTokenCommand, RequestResponse<AuthResult>>
{
    public async Task<RequestResponse<AuthResult>> Handle(RotateRefreshTokenCommand request, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var affectedRows = await repository.GetAll()
            .Where(rt => rt.Id == request.TokenId
                      && !rt.IsUsed
                      && !rt.IsRevoked
                      && rt.ExpiresAt > now)
            .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.IsUsed, true), ct);

        if (affectedRows == 0)
            return RefreshTokenErrors.Unauthorized<AuthResult>();

        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
            return RefreshTokenErrors.Unauthorized<AuthResult>();

        var role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        if (role is null)
            return RefreshTokenErrors.Unauthorized<AuthResult>();

        var accessToken = jwtService.GenerateAccessToken(user, role);
        var newRefreshToken = await tokenService.CreateAsync(user.Id, ct);

        return RequestResponse<AuthResult>.Ok(new AuthResult(
            accessToken,
            now.AddMinutes(15),
            newRefreshToken.Token,
            newRefreshToken.ExpiresAt,
            new UserDto(user.Id, user.FullName, user.Email!, role)));
    }
}