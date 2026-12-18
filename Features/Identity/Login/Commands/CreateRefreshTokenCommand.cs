using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Login.Commands
{
    public record CreateRefreshTokenCommand(Guid UserId, string TokenHash, DateTime ExpiresAt)
        : IRequest<RequestResponse<bool>>;
}
