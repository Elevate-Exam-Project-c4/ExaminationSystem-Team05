using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Queries
{
    public sealed record GetRefreshTokenQuery(string TokenHash)
        : IRequest<RequestResponse<RefreshTokenInfo>>;
}
