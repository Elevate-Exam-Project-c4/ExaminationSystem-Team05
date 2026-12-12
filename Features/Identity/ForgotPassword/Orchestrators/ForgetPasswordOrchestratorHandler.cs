using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Email;
using exam_system.Features.Shared.OTP;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{
    public class ForgetPasswordOrchestratorHandler(
        UserManager<ApplicationUser> userManager,
        IGenericRepository<OtpCode> otpRepository,
        IOtpService otpService,
        IUnitOfWork unitOfWork,
        IEmailService emailService)
        : IRequestHandler<ForgetPasswordOrchestrator, RequestResponse<ForgotPasswordResponse>>
    {
        private const int OtpExpiryMinutes = 10;
        private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(30);

        public async Task<RequestResponse<ForgotPasswordResponse>> Handle(
            ForgetPasswordOrchestrator request, CancellationToken cancellationToken)
        {
            var response = RequestResponse<ForgotPasswordResponse>.Ok(
                new ForgotPasswordResponse("If this email is registered, a code has been sent"));

            // user not found OR email not confirmed -> neutral
            var user = await userManager.FindByEmailAsync(request.Email.Trim());
            if (user is null || !user.EmailConfirmed)
                return response;

            // 30s cooldown check
            var latestCreatedAt = await otpRepository.GetAll()
                .Where(o => o.Email == user.Email)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => (DateTime?)o.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestCreatedAt.HasValue && DateTime.UtcNow - latestCreatedAt.Value < ResendCooldown)
                return response;

            // invalidate all previous unused codes
            await otpRepository.GetAll()
                .Where(o => o.Email == user.Email && !o.IsUsed && !o.IsResend)
                .ExecuteUpdateAsync(x => x.SetProperty(o => o.IsResend, true), cancellationToken);

            // generate + hash
            var newCode = otpService.GenerateCode();
            var hashCode = otpService.HashCode(user.NormalizedEmail!, newCode);

            var now = DateTime.UtcNow;

            await otpRepository.AddAsync(new OtpCode
            {
                Email = user.Email!,
                CodeHash = hashCode,
                CreatedAt = now,
                ExpiresAt = now.AddMinutes(OtpExpiryMinutes),
                AttemptCount = 0,
                IsUsed = false,
                IsResend = false
            }, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            // send the email
            await emailService.SendAsync(
                user.Email!,
                user.FullName,
                "Reset your password",
                OtpEmailTemplate.PasswordReset(user.FullName, newCode, OtpExpiryMinutes),
                cancellationToken);

            return response;
        }
    }
}