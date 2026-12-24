using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Identity.RefreshToken.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Orchestrators;

public class RefreshTokenOrchestratorHandler(
    IMediator mediator,
    IRefreshTokenService tokenService,
    ILogger<RefreshTokenOrchestratorHandler> logger)
    : IRequestHandler<RefreshTokenOrchestratorCommand, RequestResponse<AuthResult>>
{
    public async Task<RequestResponse<AuthResult>> Handle(
        RefreshTokenOrchestratorCommand request, CancellationToken ct)
    {
        var hash = tokenService.Hash(request.RefreshToken);

        var tokenResponse = await mediator.Send(new GetRefreshTokenQuery(hash), ct);
        if (!tokenResponse.Success || tokenResponse.Data is not { } token)
            return RefreshTokenErrors.Unauthorized<AuthResult>();

        if (token.IsUsed)
        {
            var revoked = await mediator.Send(new RevokeUserTokensCommand(token.UserId), ct);
            if (!revoked.Success)
                logger.LogError("Could not revoke tokens after reuse for user {UserId}", token.UserId);

            return RefreshTokenErrors.Unauthorized<AuthResult>();
        }

        if (token.IsRevoked || token.ExpiresAt <= DateTime.UtcNow)
            return RefreshTokenErrors.Unauthorized<AuthResult>();

        // read the profile before rotating: if this fails, the token is not consumed yet
        var profile = await mediator.Send(new GetUserProfileQuery(token.UserId), ct);
        if (!profile.Success || profile.Data is not { } user)
            return RefreshTokenErrors.Unauthorized<AuthResult>();

        var rotation = await mediator.Send(
            new RotateRefreshTokenOrchestratorCommand(token.Id, token.UserId), ct);
        if (!rotation.Success || rotation.Data is not { } tokens)
            return RequestResponse<AuthResult>.Fail(rotation.StatusCode, rotation.Errors!);

        return RequestResponse<AuthResult>.Ok(new AuthResult(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAt,
            tokens.RefreshToken,
            tokens.RefreshTokenExpiresAt,
            user));
    }
}