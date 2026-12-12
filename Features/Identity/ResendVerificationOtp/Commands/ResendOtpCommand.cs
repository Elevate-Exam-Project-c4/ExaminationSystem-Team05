using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ResendVerificationOtp.Commands
{
    public record ResendOtpCommand(string Email) : IRequest<RequestResponse>;

}
