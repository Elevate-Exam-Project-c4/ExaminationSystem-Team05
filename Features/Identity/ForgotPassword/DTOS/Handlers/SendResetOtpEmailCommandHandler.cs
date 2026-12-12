using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.Setitngs;
using exam_system.Features.Shared.Email;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.DTOS.Handlers
{
    public class SendResetOtpEmailCommandHandler(IEmailService emailService)
        : IRequestHandler<SendResetOtpEmailCommand, Unit>
    {
        public async Task<Unit> Handle(SendResetOtpEmailCommand request, CancellationToken cancellationToken)
        {
            // send code
            await emailService.SendAsync(
                request.Email,
                request.FullName,
                "Reset Password OTP",
                OtpEmailTemplate.PasswordReset(
                    request.FullName,
                    request.Code,
                    ResetPasswordSettings.OtpExpiryMinutes),
                cancellationToken);

            return Unit.Value;
        }
    }
}