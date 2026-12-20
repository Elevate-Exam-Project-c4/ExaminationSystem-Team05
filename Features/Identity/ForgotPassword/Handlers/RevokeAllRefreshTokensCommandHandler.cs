using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class RevokeAllRefreshTokensCommandHandler(
        IGenericRepository<RefreshTokenEntity> refreshTokenRepository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<RevokeAllRefreshTokensCommand, Unit>
    {
        public async Task<Unit> Handle(RevokeAllRefreshTokensCommand request, CancellationToken ct)
        {
            var tokens = await refreshTokenRepository.GetAll()
                .Where(r => r.UserId == request.UserId && !r.IsRevoked)
                .ToListAsync(ct);

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
                refreshTokenRepository.Update(token);
            }

            await unitOfWork.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
