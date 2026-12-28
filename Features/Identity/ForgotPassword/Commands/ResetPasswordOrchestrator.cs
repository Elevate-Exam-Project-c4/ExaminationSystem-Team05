using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public sealed record ResetPasswordOrchestrator(
        string Email,
        string resetToken,
        string NewPassword,
        string ConfirmPassword
        ) : IRequest<RequestResponse>;

}
