using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{
    public class ResetPasswordOrchestratorHandler(
        IMediator mediator,
        IUnitOfWork unitOfWork)
        : IRequestHandler<ResetPasswordOrchestrator, RequestResponse>
    {
        public async Task<RequestResponse> Handle(ResetPasswordOrchestrator request, CancellationToken ct)
        {
            // 1) user exists + confirmed?
            var eligible = await mediator.Send(new GetResetEligibleUserQuery(request.Email), ct);
            if (!eligible.Success)
                return RequestResponse.Fail(eligible.StatusCode, eligible.Errors);

            if (eligible.Data is not { } user)
                return RequestResponse.Fail(StatusCodes.Status400BadRequest,
                    new Dictionary<string, string[]>
                    {
            { "ResetToken", ["Invalid or expired reset token"] }
                    });

            return await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                // change password (validates the token too)
                var reset = await mediator.Send(
                    new ResetPasswordWithTokenCommand(user.UserId, request.resetToken, request.NewPassword), ct);

                if (!reset.Success)
                    return reset;

                // revoke all refresh tokens (all devices)
                var revoked = await mediator.Send(new RevokeAllRefreshTokensCommand(user.UserId), ct);

                if (!revoked.Success)
                    return RequestResponse.Fail(revoked.StatusCode, revoked.Errors);


                return RequestResponse.Ok();   // helper will commit

            }, ct);
        }
    }
}
