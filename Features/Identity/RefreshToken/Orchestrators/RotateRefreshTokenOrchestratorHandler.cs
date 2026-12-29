using exam_system.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.TokenService;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.RefreshToken.Orchestrators;

public class RotateRefreshTokenOrchestratorHandler(
    UserManager<ApplicationUser> userManager,
    IJwtService jwtService,
    IRefreshTokenService tokenService,
    IMediator mediator)
    : IRequestHandler<RotateRefreshTokenOrchestratorCommand, RequestResponse<RotatedTokensResult>>
{
    public async Task<RequestResponse<RotatedTokensResult>> Handle(
        RotateRefreshTokenOrchestratorCommand request, CancellationToken ct)
    {
        var marked = await mediator.Send(
            new MarkRefreshTokenAsUsedCommand(request.TokenId, request.UserId), ct);

        if (!marked.Success)
            return RequestResponse<RotatedTokensResult>.Fail(marked.StatusCode, marked.Errors);

        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null || user.IsDeleted || !user.EmailConfirmed ||
            user.AccountStatus != AccountStatus.Active)
        {
            return RefreshTokenErrors.Unauthorized<RotatedTokensResult>();
        }

        var role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        if (role is null)
            return RefreshTokenErrors.Unauthorized<RotatedTokensResult>();

        var activity = await mediator.Send(new UpdateUserLastActivityCommand(user.Id), ct);

        if (!activity.Success)
            return RequestResponse<RotatedTokensResult>.Fail(activity.StatusCode, activity.Errors);

        var accessToken = jwtService.GenerateAccessToken(user.Id, user.Email!, user.FullName, role);
        var newRefreshToken = tokenService.Generate();
        var hashedToken = tokenService.Hash(newRefreshToken.Token);

        var created = await mediator.Send(new CreateRefreshTokenCommand(
            user.Id, hashedToken, newRefreshToken.ExpiresAt), ct);

        if (!created.Success)
            return RequestResponse<RotatedTokensResult>.Fail(created.StatusCode, created.Errors);

        return RequestResponse<RotatedTokensResult>.Ok(new RotatedTokensResult(
            accessToken.Token,
            accessToken.ExpiresAt,
            newRefreshToken.Token,
            newRefreshToken.ExpiresAt));
    }
}