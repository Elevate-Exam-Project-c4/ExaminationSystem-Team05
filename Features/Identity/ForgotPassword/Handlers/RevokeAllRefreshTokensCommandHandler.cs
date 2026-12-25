using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class RevokeAllRefreshTokensCommandHandler(
        IGenericRepository<RefreshTokenEntity> refreshTokenRepository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<RevokeAllRefreshTokensCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(RevokeAllRefreshTokensCommand request, CancellationToken ct)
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

            return RequestResponse.Ok();
        }
    }
}
