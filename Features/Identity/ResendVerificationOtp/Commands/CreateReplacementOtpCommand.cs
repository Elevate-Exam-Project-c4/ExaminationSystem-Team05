using exam_system.Features.Identity.ResendVerificationOtp.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ResendVerificationOtp.Commands
{
    public sealed record CreateReplacementOtpCommand(string Email)
        : IRequest<RequestResponse<ReplacementOtpResult>>;
}
