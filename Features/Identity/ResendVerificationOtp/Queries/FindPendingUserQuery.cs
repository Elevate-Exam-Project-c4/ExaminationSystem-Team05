using exam_system.Features.Identity.ResendVerificationOtp.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ResendVerificationOtp.Queries
{
    public sealed record FindPendingUserQuery(string Email) 
        : IRequest<RequestResponse<PendingUserDto>>;
}
