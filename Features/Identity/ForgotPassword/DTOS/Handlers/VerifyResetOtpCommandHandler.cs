using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Identity.ForgotPassword.Setitngs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.OTP;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Features.Identity.ForgotPassword.DTOS.Handlers
{
    public class VerifyResetOtpCommandHandler(
        IOtpService otpService,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager)
        : IRequestHandler<VerifyResetOtpCommand, RequestResponse<VerifyOtpDto>>
    {
        public async Task<RequestResponse<VerifyOtpDto>> Handle(VerifyResetOtpCommand request, CancellationToken ct)
        {
            var otp = request.Otp;

            var invalidCode = RequestResponse<VerifyOtpDto>.Fail(
                StatusCodes.Status400BadRequest,
                new Dictionary<string, string[]> { { "Code", [ "Invalid code" ] } });

            // expired -> distinct error (AC 04)
            if (otp.ExpiresAt < DateTime.UtcNow)
                return RequestResponse<VerifyOtpDto>.Fail(
                    StatusCodes.Status400BadRequest,
                    new Dictionary<string, string[]> { { "Code", ["Code expired"] } });

    
            if (otp.AttemptCount >= ResetPasswordSettings.MaxOtpAttempts)
                return invalidCode;

            // constant-time comparison
            var expectedHash = otpService.HashCode(request.User.NormalizedEmail!, request.Code);
            var isMatch = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expectedHash),
                Encoding.UTF8.GetBytes(otp.CodeHash));

            if (!isMatch)
            {
                otp.AttemptCount++;

                if (otp.AttemptCount >= ResetPasswordSettings.MaxOtpAttempts)
                    otp.IsUsed = true;


                await unitOfWork.SaveChangesAsync(ct);
                return invalidCode;
            }


            var token = await userManager.GeneratePasswordResetTokenAsync(request.User);

            otp.IsUsed = true;
            await unitOfWork.SaveChangesAsync(ct);

            return RequestResponse<VerifyOtpDto>.Ok(new VerifyOtpDto(token));
        }
    }
}
