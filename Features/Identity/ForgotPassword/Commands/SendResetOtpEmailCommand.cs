using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record SendResetOtpEmailCommand(string Email, string FullName, string Code) : IRequest;

}
