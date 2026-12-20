using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.RefreshToken.Handlers;

public class RevokeUserTokensCommandHandler(IGenericRepository<RefreshTokenEntity> repository)
    : IRequestHandler<RevokeUserTokensCommand, RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(RevokeUserTokensCommand request, CancellationToken ct)
    {
        await repository.GetAll()
            .Where(rt => rt.UserId == request.UserId && !rt.IsRevoked)
            .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.IsRevoked, true), ct);

        return RequestResponse<bool>.Ok(true);
    }
}