using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Identity.Login.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.TokenService;
using MediatR;

namespace exam_system.Features.Identity.Login.Orchestrators
{
    public class CompleteLoginSessionOrchestrator(
        IMediator mediator,
        IRefreshTokenService refreshTokenService,
        IJwtService jwtService)
        : IRequestHandler<CompleteLoginSessionOrchestratorCommand, RequestResponse<CompleteLoginSessionResult>>
    {
        public async Task<RequestResponse<CompleteLoginSessionResult>> Handle(
            CompleteLoginSessionOrchestratorCommand request, CancellationToken cancellationToken)
        {
            // 1. update the user (reset failed count, record activity)
            var createdResult = await mediator.Send(
                new CreateLoginSessionCommand(request.UserId, request.VerifiedSecurityStamp),
                cancellationToken);

            if (!createdResult.Success)
                return RequestResponse<CompleteLoginSessionResult>.Fail(
                    createdResult.StatusCode, createdResult.Errors);

            // 2. read the user data for the response
            var sessionResult = await mediator.Send(
                new GetLoginSessionDataQuery(request.UserId), cancellationToken);

            if (!sessionResult.Success || sessionResult.Data is not { } sessionData)
                return RequestResponse<CompleteLoginSessionResult>.Fail(
                    sessionResult.StatusCode, sessionResult.Errors);

            // 3. generate the refresh token and store only its hash
            var refreshToken = refreshTokenService.Generate();
            var hashedToken = refreshTokenService.Hash(refreshToken.Token);

            var refreshTokenResult = await mediator.Send(
                new CreateRefreshTokenCommand(request.UserId, hashedToken, refreshToken.ExpiresAt),
                cancellationToken);

            if (!refreshTokenResult.Success)
                return RequestResponse<CompleteLoginSessionResult>.Fail(
                    refreshTokenResult.StatusCode, refreshTokenResult.Errors);

            // 4. generate the access token
            var accessToken = jwtService.GenerateAccessToken(
                sessionData.UserId, sessionData.Email, sessionData.FullName, sessionData.Role);

            // 5. return the result
            return RequestResponse<CompleteLoginSessionResult>.Ok(
                new CompleteLoginSessionResult(
                    accessToken.Token,
                    refreshToken.Token,
                    refreshToken.ExpiresAt,
                    sessionData));
        }
    }
}