using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Identity.RefreshToken.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.RefreshToken.Handlers;

public class GetRefreshTokenQueryHandler(IGenericRepository<RefreshTokenEntity> repository)
    : IRequestHandler<GetRefreshTokenQuery, RequestResponse<RefreshTokenInfo>>
{
    public async Task<RequestResponse<RefreshTokenInfo>> Handle(GetRefreshTokenQuery request, CancellationToken ct)
    {
        var token = await repository.GetAll()
            .Where(rt => rt.TokenHash == request.TokenHash && !rt.IsDeleted)
            .Select(rt => new RefreshTokenInfo(rt.Id, rt.UserId, rt.IsUsed, rt.IsRevoked, rt.ExpiresAt))
            .FirstOrDefaultAsync(ct);

        return token is null
            ? RefreshTokenErrors.Unauthorized<RefreshTokenInfo>()
            : RequestResponse<RefreshTokenInfo>.Ok(token);
    }
}