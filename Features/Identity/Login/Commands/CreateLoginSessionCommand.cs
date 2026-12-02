using exam_system.Common.Behaviors;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Login.Commands
{
    public record CreateLoginSessionCommand(Guid UserId)
        : IRequest<RequestResponse<LoginResult>>, ITransactionalRequest;
}
