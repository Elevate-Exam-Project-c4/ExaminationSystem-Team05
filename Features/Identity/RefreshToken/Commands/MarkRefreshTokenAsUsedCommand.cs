using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands
{
    public record MarkRefreshTokenAsUsedCommand(Guid TokenId, Guid UserId)
        : IRequest<RequestResponse<bool>>;
}
