using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Shared;
using MediatR;

public class VerifyResetCodeOrchestratorHandler(IMediator mediator)
    : IRequestHandler<VerifyResetCodeOrchestrator, RequestResponse<VerifyOtpDto>>
{
    public async Task<RequestResponse<VerifyOtpDto>> Handle(VerifyResetCodeOrchestrator request, CancellationToken ct)
    {
        var invalidCode = RequestResponse<VerifyOtpDto>.Fail(
            StatusCodes.Status400BadRequest,
            new Dictionary<string, string[]> { { "Code", ["Invalid code"] } });

        // 1) eligible user? (exists, confirmed, not deleted)
        var eligible = await mediator.Send(new GetResetEligibleUserQuery(request.Email), ct);
        if (!eligible.Success)
            return RequestResponse<VerifyOtpDto>.Fail(eligible.StatusCode, eligible.Errors);

        if (eligible.Data is not { } user) return invalidCode;

        // 2) verify + issue token (the handler loads and updates the OTP itself)
        return await mediator.Send(new VerifyResetOtpCommand(user.UserId, request.Code), ct);
    }
}