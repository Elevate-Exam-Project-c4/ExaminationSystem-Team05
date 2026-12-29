using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands
{
    public record CreateRefreshTokenCommand(Guid UserId, string TokenHash, DateTime ExpiresAt)
        : IRequest<RequestResponse<bool>>;

}
