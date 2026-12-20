using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Identity.Login.Handlers
{
    public class CreateRefreshTokenCommandHandler(IGenericRepository<RefreshToken> refreshTokensRepository)
        : IRequestHandler<CreateRefreshTokenCommand, RequestResponse<bool>>
    {
        public async Task<RequestResponse<bool>> Handle(CreateRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            // add the refresh token to the database
            await refreshTokensRepository.AddAsync(new RefreshToken
            {
                UserId = request.UserId,
                TokenHash = request.TokenHash,
                ExpiresAt = request.ExpiresAt
            }, cancellationToken);

            return RequestResponse<bool>.Ok(true);
        }
    }
}
