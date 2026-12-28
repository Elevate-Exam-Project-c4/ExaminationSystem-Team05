using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.RefreshToken.Handlers;

public class MarkRefreshTokenAsUsedCommandHandler(
    IGenericRepository<RefreshTokenEntity> repository)
    : IRequestHandler<MarkRefreshTokenAsUsedCommand, RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(MarkRefreshTokenAsUsedCommand request, CancellationToken ct)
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

        return affectedRows == 0
            ? RefreshTokenErrors.Unauthorized<bool>()
            : RequestResponse<bool>.Ok(true);
    }
}