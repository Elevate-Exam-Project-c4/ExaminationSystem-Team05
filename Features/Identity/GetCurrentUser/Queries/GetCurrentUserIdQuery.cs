using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.GetCurrentUser.Queries
{
    public record GetCurrentUserIdQuery : IRequest<RequestResponse<Guid>>;
     

}
