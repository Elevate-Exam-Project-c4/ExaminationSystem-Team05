using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Shared;
using MediatR;

public class ForgetPasswordOrchestratorHandler(IMediator mediator)
    : IRequestHandler<ForgetPasswordOrchestrator, RequestResponse<ForgotPasswordResponse>>
{
    public async Task<RequestResponse<ForgotPasswordResponse>> Handle(
        ForgetPasswordOrchestrator request, CancellationToken ct)
    {
        var neutral = RequestResponse<ForgotPasswordResponse>.Ok(
            new ForgotPasswordResponse("If this email is registered, a code has been sent"));

        // 1) eligible user?
        var user = await mediator.Send(new GetResetEligibleUserQuery(request.Email), ct);
        if (user is null) return neutral;

        // 2) cooldown?
        var inCooldown = await mediator.Send(new IsInResendCooldownQuery(user.Email!), ct);
        if (inCooldown) return neutral;

        // 3) invalidate old + create new (atomic)
        var code = await mediator.Send(new IssueResetOtpCommand(user), ct);

        // 4) send email (after save)
        await mediator.Send(new SendResetOtpEmailCommand(user.Email!, user.FullName, code), ct);

        return neutral;
    }
}