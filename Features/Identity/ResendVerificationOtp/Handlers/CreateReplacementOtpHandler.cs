using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.OTP;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using exam_system.Features.Identity.ResendVerificationOtp.DTOS;

namespace exam_system.Features.Identity.ResendVerificationOtp.Handlers
{
    public class CreateReplacementOtpHandler(
        IUnitOfWork unitOfWork,
        IGenericRepository<OtpCode> otpRepo,
        TimeProvider clock,
        IOtpService otp)
        : IRequestHandler<CreateReplacementOtpCommand, RequestResponse<ReplacementOtpResult>>
    {
        private static readonly TimeSpan Window = TimeSpan.FromHours(1);
        private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(10);
        private const int MaxResends = 3;

        public async Task<RequestResponse<ReplacementOtpResult>> Handle(
            CreateReplacementOtpCommand request, CancellationToken ct)
        {

            var email = request.Email;

            try
            {
                return await unitOfWork.ExecuteInTransactionAsync(async () =>
                {
                    var now = clock.GetUtcNow().UtcDateTime;
                    var since = now - Window;

                    var recent = await otpRepo.GetAll()
                        .IgnoreQueryFilters()
                        .Where(c => c.Email == email && c.IsResend && c.CreatedAt > since)
                        .OrderBy(c => c.CreatedAt)
                        .Select(c => c.CreatedAt)
                        .ToListAsync(ct);

                    if (recent.Count >= MaxResends)
                        return TooManyRequests(recent[recent.Count - MaxResends] + Window - now);


                    var active = await otpRepo.GetAll()
                        .AsTracking()
                        .Where(c => c.Email == email && !c.IsUsed && !c.IsDeleted)
                        .ToListAsync(ct);

                    foreach (var old in active)
                    {
                        old.IsUsed = true;
                        old.UpdatedAt = now;
                    }

            
                    await unitOfWork.SaveChangesAsync(ct);


                    var code = otp.GenerateCode();
                    await otpRepo.AddAsync(new OtpCode
                    {
                        Email = email,
                        CodeHash = otp.HashCode(email, code),
                        CreatedAt = now,
                        UpdatedAt = now,
                        ExpiresAt = now + Ttl,
                        AttemptCount = 0,
                        IsResend = true
                    }, ct);

                    await unitOfWork.SaveChangesAsync(ct);
                    return RequestResponse<ReplacementOtpResult>.Ok(new ReplacementOtpResult(code));
                }, ct, IsolationLevel.Serializable);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                unitOfWork.ClearChangeTracker();
                return Conflict();
            }
            catch (SqlException ex) when (ex.Number == 1205)
            {
                unitOfWork.ClearChangeTracker();
                return Conflict();
            }
        }

        private static RequestResponse<ReplacementOtpResult> Conflict() =>
            RequestResponse<ReplacementOtpResult>.Fail(409, new Dictionary<string, string[]>());

        private static RequestResponse<ReplacementOtpResult> TooManyRequests(TimeSpan retryAfter)
        {
            var seconds = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds));
            return RequestResponse<ReplacementOtpResult>.Fail(429, new Dictionary<string, string[]>
            {
                ["RetryAfterSeconds"] = [seconds.ToString()],
                ["Otp"] = [$"Too many resend requests. Try again in {seconds} seconds."]
            });
        }
    }
}