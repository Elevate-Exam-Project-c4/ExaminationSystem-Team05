using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Login.Queries
{
    public sealed record GetLoginSessionDataQuery(Guid UserId) :
        IRequest<RequestResponse<LoginSessionResult>>;

}
