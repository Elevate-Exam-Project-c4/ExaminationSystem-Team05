using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.DTOS.Handlers
{
    public class GetLatestResetOtpQueryHandler(IGenericRepository<PasswordResetOtp> otpRepository)
        : IRequestHandler<GetLatestResetOtpQuery, PasswordResetOtp?>
    {
        public async Task<PasswordResetOtp?> Handle(GetLatestResetOtpQuery request, CancellationToken ct)
        {
            return await otpRepository.GetAll()
                .Where(o => o.UserId == request.UserId && !o.IsUsed && !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync(ct);
        }
    }
}
