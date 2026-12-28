using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{
    public class ForgetPasswordOrchestratorHandler(
        IMediator mediator,
        ILogger<ForgetPasswordOrchestratorHandler> logger)
        : IRequestHandler<ForgetPasswordOrchestrator, RequestResponse<ForgotPasswordResponse>>
    {
        public async Task<RequestResponse<ForgotPasswordResponse>> Handle(
            ForgetPasswordOrchestrator request, CancellationToken ct)
        {
            var neutral = RequestResponse<ForgotPasswordResponse>.Ok(
                new ForgotPasswordResponse("If this email is registered, a code has been sent"));

            // 1) eligible user?
            var eligible = await mediator.Send(new GetResetEligibleUserQuery(request.Email), ct);
            if (!eligible.Success)
            {
                logger.LogError("Failed to read reset eligibility (status {StatusCode})", eligible.StatusCode);
                return neutral;
            }

            if (eligible.Data is not { } user) return neutral;

            // 2) cooldown?
            var cooldown = await mediator.Send(new IsInResendCooldownQuery(user.UserId), ct);
            if (!cooldown.Success)
            {
                logger.LogError("Failed to check resend cooldown for user {UserId}", user.UserId);
                return neutral;
            }

            if (cooldown.Data) return neutral;

            // 3) invalidate old + create new (atomic)
            var issued = await mediator.Send(new IssueResetOtpCommand(user.UserId), ct);
            if (!issued.Success)
            {
                logger.LogError("Failed to issue reset OTP for user {UserId}", user.UserId);
                return neutral;
            }

            // 4) send email (after commit); a failure must not change the response
            try
            {
                await mediator.Send(
                    new SendResetOtpEmailCommand(user.Email!, user.FullName, issued.Data!), ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send reset email for user {UserId}", user.UserId);
            }

            return neutral;
        }
    }
}