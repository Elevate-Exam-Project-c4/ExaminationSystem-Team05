using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Identity.ForgotPassword.Setitngs;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.DTOS.Handlers
{
    public class IsInResendCooldownQueryHandler(IGenericRepository<PasswordResetOtp> otpRepository)
        : IRequestHandler<IsInResendCooldownQuery, bool>
    {
        public async Task<bool> Handle(IsInResendCooldownQuery request, CancellationToken cancellationToken)
        {
            var lastCreatedAt = await otpRepository.GetAll()
             .Where(o => o.UserId == request.UserId)
             .OrderByDescending(o => o.CreatedAt)
             .Select(o => (DateTime?)o.CreatedAt)
             .FirstOrDefaultAsync(cancellationToken);

            return lastCreatedAt.HasValue
                        && DateTime.UtcNow - lastCreatedAt.Value < ResetPasswordSettings.ResendCooldown;
        }
    }
}
