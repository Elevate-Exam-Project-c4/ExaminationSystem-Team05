using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{
    public class VerifyResetCodeOrchestratorHandler(IMediator mediator)
        : IRequestHandler<VerifyOtpCommand, RequestResponse<VerifyOtpDto>>
    {
        public async Task<RequestResponse<VerifyOtpDto>> Handle(VerifyOtpCommand request, CancellationToken ct)
        {
            var invalidCode = RequestResponse<VerifyOtpDto>.Fail(
                StatusCodes.Status400BadRequest,
                new Dictionary<string, string[]> { { "Code", new[] { "Invalid code" } } });

            // 1) eligible user?
            var user = await mediator.Send(new GetResetEligibleUserQuery(request.Email), ct);
            if (user is null) return invalidCode;

            // 2) latest active code?
            var otp = await mediator.Send(new GetLatestResetOtpQuery(user.Id), ct);
            if (otp is null) return invalidCode;

            // 3) verify + issue token
            return await mediator.Send(new VerifyResetOtpCommand(user, otp, request.Code), ct);
        }
    }
}
