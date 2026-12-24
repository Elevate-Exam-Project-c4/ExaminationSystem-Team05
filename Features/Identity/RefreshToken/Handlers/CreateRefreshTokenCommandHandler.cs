using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.RefreshToken.Handlers
{
    public class CreateRefreshTokenCommandHandler(IGenericRepository<RefreshTokenEntity> refreshTokensRepository)
        : IRequestHandler<CreateRefreshTokenCommand, RequestResponse<bool>>
    {
        public async Task<RequestResponse<bool>> Handle(CreateRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            // add the refresh token to the database
            await refreshTokensRepository.AddAsync(new RefreshTokenEntity
            {
                UserId = request.UserId,
                TokenHash = request.TokenHash,
                ExpiresAt = request.ExpiresAt
            }, cancellationToken);

            return RequestResponse<bool>.Ok(true);
        }
    }
}
