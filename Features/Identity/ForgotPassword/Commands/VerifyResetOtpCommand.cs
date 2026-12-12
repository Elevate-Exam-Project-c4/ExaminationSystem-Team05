using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record VerifyResetOtpCommand(ApplicationUser User, PasswordResetOtp Otp, string Code)
        : IRequest<RequestResponse<VerifyOtpDto>>;
}
