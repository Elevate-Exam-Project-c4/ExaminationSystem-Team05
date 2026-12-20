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
using Microsoft.EntityFrameworkCore;

public class VerifyResetOtpCommandHandler(
    IGenericRepository<PasswordResetOtp> otpRepository,
    IOtpService otpService,
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager)
    : IRequestHandler<VerifyResetOtpCommand, RequestResponse<VerifyOtpDto>>
{
    public async Task<RequestResponse<VerifyOtpDto>> Handle(VerifyResetOtpCommand request, CancellationToken ct)
    {
        var invalidCode = RequestResponse<VerifyOtpDto>.Fail(
            StatusCodes.Status400BadRequest,
            new Dictionary<string, string[]> { { "Code", new[] { "Invalid code" } } });

        // 1) user
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null) return invalidCode;

        // 2) latest active OTP (loaded here, by the handler that mutates it)
        var otp = await otpRepository.GetAll()
            .Where(o => o.UserId == request.UserId && !o.IsUsed && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(ct);

        if (otp is null) return invalidCode;

        // 3) expired -> distinct error (AC 04)
        if (otp.ExpiresAt <= DateTime.UtcNow)
            return RequestResponse<VerifyOtpDto>.Fail(
                StatusCodes.Status400BadRequest,
                new Dictionary<string, string[]> { { "Code", ["Code expired"] } });

        // 4) too many attempts
        if (otp.AttemptCount >= ResetPasswordSettings.MaxOtpAttempts)
            return invalidCode;

        // 5) constant-time comparison
        var expectedHash = otpService.HashCode(user.NormalizedEmail!, request.Otp);
        var isMatch = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedHash),
            Encoding.UTF8.GetBytes(otp.CodeHash));

        // 6) wrong code: count the attempt and SAVE it before returning the error
        if (!isMatch)
        {
            otp.AttemptCount++;

            if (otp.AttemptCount >= ResetPasswordSettings.MaxOtpAttempts)
                otp.IsUsed = true;

            otpRepository.Update(otp);
            await unitOfWork.SaveChangesAsync(ct);

            return invalidCode;
        }

        // 7) correct code: generate token, then consume the OTP
        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        otp.IsUsed = true;
        otpRepository.Update(otp);
        await unitOfWork.SaveChangesAsync(ct);

        return RequestResponse<VerifyOtpDto>.Ok(new VerifyOtpDto(token));
    }
}