using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Identity.RefreshToken.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Orchestrators;

public class RefreshTokenOrchestratorHandler(IMediator mediator, IRefreshTokenService tokenService)
    : IRequestHandler<RefreshTokenCommand, RequestResponse<AuthResult>>
{
    public async Task<RequestResponse<AuthResult>> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var hash = tokenService.Hash(request.RefreshToken);

        var response = await mediator.Send(new GetRefreshTokenQuery(hash), ct);
        if (!response.Success || response.Data is not { } token)
            return RefreshTokenErrors.Unauthorized<AuthResult>();

        if (token.IsUsed)
        {
            await mediator.Send(new RevokeUserTokensCommand(token.UserId), ct);
            return RefreshTokenErrors.Unauthorized<AuthResult>();
        }

        if (token.IsRevoked || token.ExpiresAt <= DateTime.UtcNow)
            return RefreshTokenErrors.Unauthorized<AuthResult>();

        return await mediator.Send(new RotateRefreshTokenCommand(token.Id, token.UserId), ct);
    }
}