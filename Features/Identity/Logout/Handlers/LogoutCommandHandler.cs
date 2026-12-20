using exam_system.Features.Identity.Logout.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.Logout.Handlers;

public class LogoutCommandHandler(
    IGenericRepository<RefreshTokenEntity> repository,
    IRefreshTokenService tokenService)
    : IRequestHandler<LogoutCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(LogoutCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return RequestResponse.Ok();

        var hash = tokenService.Hash(request.RefreshToken);

        await repository.GetAll()
            .Where(rt => rt.TokenHash == hash && !rt.IsRevoked)
            .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.IsRevoked, true), ct);

        return RequestResponse.Ok();
    }
}