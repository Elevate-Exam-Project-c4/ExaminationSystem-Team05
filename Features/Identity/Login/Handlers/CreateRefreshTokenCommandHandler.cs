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
        public Task<RequestResponse<bool>> Handle(CreateRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            // add the refresh token to the database
            var addTokenResult = refreshTokensRepository.AddAsync(new RefreshToken
            {
                UserId = request.UserId,
                TokenHash = request.TokenHash,
                ExpiresAt = request.ExpiresAt
            }, cancellationToken);

            return addTokenResult.IsCompletedSuccessfully
                ? Task.FromResult(RequestResponse<bool>.Ok(true))
                : Task.FromResult(RequestResponse<bool>.Fail());
        }
    }
}
