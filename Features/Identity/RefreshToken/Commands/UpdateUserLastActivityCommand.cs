using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands
{
    public record UpdateUserLastActivityCommand(Guid UserId)
        : IRequest<RequestResponse<bool>>;
}
