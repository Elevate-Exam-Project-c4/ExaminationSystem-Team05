using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record VerifyResetCodeOrchestrator(string Email, string Code)
        : IRequest<RequestResponse<VerifyOtpDto>>;
}
