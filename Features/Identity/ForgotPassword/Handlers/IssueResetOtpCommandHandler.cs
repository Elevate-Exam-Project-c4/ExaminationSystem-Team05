using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.Setitngs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.OTP;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class IssueResetOtpCommandHandler(
        IGenericRepository<PasswordResetOtp> otpRepository,
        IOtpService otpService,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager)
        : IRequestHandler<IssueResetOtpCommand, RequestResponse<string>>
    {
        public async Task<RequestResponse<string>> Handle(IssueResetOtpCommand request, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(request.UserId.ToString());
            if(user is null)
                return RequestResponse<string>.Fail(
                    StatusCodes.Status404NotFound,
                    new Dictionary<string, string[]>
                    {
                        { "UserId", ["User not found"] }
                    });

            return await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var now = DateTime.UtcNow;

                // invalidate previous unused codes
                var oldCodes = await otpRepository.GetAll()
                    .Where(o => o.UserId == user.Id && !o.IsUsed && !o.IsDeleted)
                    .ToListAsync(ct);

                foreach (var old in oldCodes) {
                    old.IsUsed = true;
                    otpRepository.Update(old);
                }
                    

                // generate + hash (inside the lambda so a retry gets a matching code)
                var code = otpService.GenerateCode();

                await otpRepository.AddAsync(new PasswordResetOtp
                {
                    UserId = user.Id,
                    CodeHash = otpService.HashCode(user.NormalizedEmail!, code),
                    CreatedAt = now,
                    ExpiresAt = now.AddMinutes(ResetPasswordSettings.OtpExpiryMinutes),
                    AttemptCount = 0,
                    IsUsed = false
                }, ct);

                await unitOfWork.SaveChangesAsync(ct);

                // invalidate any outstanding reset tokens (AC 08)
                var stamp = await userManager.UpdateSecurityStampAsync(user);
                if (!stamp.Succeeded)
                    return RequestResponse<string>.Fail(
                        StatusCodes.Status500InternalServerError,
                        new Dictionary<string, string[]>
                        {
                            { "Otp", ["Failed to invalidate previous reset tokens"] }
                        });   // helper will rollback

                return RequestResponse<string>.Ok(code);   // helper will commit
            }, ct);
        }
    }
}