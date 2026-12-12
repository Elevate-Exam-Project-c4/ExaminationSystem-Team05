using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.Setitngs;
using exam_system.Features.Shared.OTP;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class IssueResetOtpCommandHandler(
        IGenericRepository<OtpCode> otpRepository,
        IOtpService otpService,
        IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        : IRequestHandler<IssueResetOtpCommand, string>
    {
        public async Task<string> Handle(IssueResetOtpCommand request, CancellationToken ct)
        {
            var user = request.User;
            var now = DateTime.UtcNow;

            // invalidate previous unused codes
            var oldCodes = await otpRepository.GetAll()
                .Where(o => o.Email == user.Email && !o.IsUsed && !o.IsResend)
                .ToListAsync(ct);

            foreach (var old in oldCodes)
                old.IsResend = true;

            // generate + hash
            var code = otpService.GenerateCode();

            await otpRepository.AddAsync(new OtpCode
            {
                Email = user.Email!,
                CodeHash = otpService.HashCode(user.NormalizedEmail!, code),
                CreatedAt = now,
                ExpiresAt = now.AddMinutes(ResetPasswordSettings.OtpExpiryMinutes),
                AttemptCount = 0,
                IsUsed = false,
                IsResend = false
            }, ct);

            // one SaveChanges = atomic
            await unitOfWork.SaveChangesAsync(ct);

            // invalidate any outstanding reset tokens (AC 08)
            await userManager.UpdateSecurityStampAsync(user);

            return code;
        }
    }
}
