using System.Security.Cryptography;
using System.Text;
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
            // get user by email, reject missing or soft-deleted accounts (same response for both)
            var user = await userManager.FindByEmailAsync(request.Email.Trim());
            if (user is null || user.IsDeleted)
                return RequestResponse<bool>.Fail(404,
                    new Dictionary<string, string[]> { ["Email"] = ["User not found."] });

            // already confirmed: idempotent success, no code is consumed
            if (user.EmailConfirmed)
                return RequestResponse<bool>.Ok(true);

            // same canonical key used by OTP issuance (registration)
            var normalizedEmail = user.NormalizedEmail;
            if (string.IsNullOrWhiteSpace(normalizedEmail))
                return RequestResponse<bool>.Fail(400,
                    new Dictionary<string, string[]> { ["Email"] = ["Invalid account email."] });

            // one timestamp used for every expiry check in this request
            var now = DateTime.UtcNow;

            // get latest unused code for this user
            var latestCode = await otpRepository.GetAll()
                .Where(o => o.Email == normalizedEmail && !o.IsUsed && !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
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

            // expired - distinct error
            if (latestCode.ExpiresAt <= now)
                return RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                {
                    ["Otp"] = ["OTP code has expired. Please request a new one."]
                });

            // hash the submitted otp (same service and argument order as registration)
            var hashedOtp = otpService.HashCode(normalizedEmail, request.Otp);

            // constant-time comparison of the hashes
            var isMatch = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(latestCode.CodeHash),
                Encoding.UTF8.GetBytes(hashedOtp));

            // wrong code: count the failed attempt (outside the transaction so it is never rolled back)
            if (!isMatch)
            {
                await otpRepository.GetAll()
                    .Where(o => o.Id == latestCode.Id
                             && !o.IsUsed
                             && !o.IsDeleted
                             && o.ExpiresAt > now
                             && o.AttemptCount < MaxAttempts)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(c => c.AttemptCount, c => c.AttemptCount + 1)
                        .SetProperty(c => c.UpdatedAt, now),
                        cancellationToken);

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
                    .Where(o => o.Id == latestCode.Id
                             && !o.IsUsed
                             && !o.IsDeleted
                             && o.ExpiresAt > now
                             && o.AttemptCount < MaxAttempts)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(c => c.IsUsed, true)
                        .SetProperty(c => c.UpdatedAt, now),
                        cancellationToken);

                if (burned == 0)
                    return RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                    {
                        ["Otp"] = ["Invalid OTP code."]
                    });

                // confirm the email, and only move Pending -> Active
                user.EmailConfirmed = true;
                if (user.AccountStatus == AccountStatus.Pending)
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