using exam_system.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.OTP;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.VerifyEmailOtp.Handlers
{
    public class VerifyEmailOtpCommandHandler(
        UserManager<ApplicationUser> userManager,
        IGenericRepository<OtpCode> otpRepository,
        IOtpService otpService,
        IUnitOfWork unitOfWork)
        : IRequestHandler<VerifyEmailOtpCommand, RequestResponse<bool>>
    {
        private const int MaxAttempts = 5;

        public async Task<RequestResponse<bool>> Handle(VerifyEmailOtpCommand request, CancellationToken cancellationToken)
        {
            // get user by email and check if it exists
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return RequestResponse<bool>.Fail(404, new Dictionary<string, string[]>
                {
                    ["Email"] = ["User not found."]
                });

            // if user already confirmed email, return success (idempotent)
            if (user.EmailConfirmed)
                return RequestResponse<bool>.Ok(true);

            // get latest unused code for this user 
            var latestCode = await otpRepository.GetAll()
                .Where(o => o.Email == user.Email && !o.IsUsed && !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestCode is null)
                return RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                {
                    ["Otp"] = ["No OTP code found for this email."]
                });

            // locked after five incorrect submissions 
            if (latestCode.AttemptCount >= MaxAttempts)
                return RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                {
                    ["Otp"] = ["Too many incorrect attempts. Please request a new OTP code."]
                });

            // expired  - distinct error
            if (latestCode.ExpiresAt <= DateTime.UtcNow)
                return RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                {
                    ["Otp"] = ["OTP code has expired. Please request a new one."]
                });

            // hash the submitted otp
            var hashedOtp = otpService.HashCode(user.NormalizedEmail!, request.Otp);

            // wrong code: count the failed attempt (outside the transaction so it is never rolled back)
            if (latestCode.CodeHash != hashedOtp)
            {
                await otpRepository.GetAll()
                    .Where(o => o.Id == latestCode.Id && o.AttemptCount < MaxAttempts)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.AttemptCount, c => c.AttemptCount + 1), cancellationToken);

                return RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                {
                    ["Otp"] = ["Invalid OTP code."]
                });
            }

            // correct code: burn it + activate the account in ONE transaction
            // Fail => automatic rollback
            return await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                // a code cannot be used twice, even in simultaneous requests (AC 06)
                var burned = await otpRepository.GetAll()
                    .Where(o => o.Id == latestCode.Id && !o.IsUsed && o.AttemptCount < MaxAttempts)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.IsUsed, true), cancellationToken);

                if (burned == 0)
                    return RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                    {
                        ["Otp"] = ["Invalid OTP code."]
                    });

                // activate the account 
                user.EmailConfirmed = true;
                user.AccountStatus = AccountStatus.Active;

                var result = await userManager.UpdateAsync(user);
                if (!result.Succeeded)
                    return RequestResponse<bool>.Fail(500, new Dictionary<string, string[]>
                    {
                        ["Otp"] = ["Failed to activate the account."]
                    });

                return RequestResponse<bool>.Ok(true);
            }, cancellationToken);
        }
    }
}