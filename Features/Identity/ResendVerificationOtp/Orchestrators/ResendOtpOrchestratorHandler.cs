using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using exam_system.Features.Identity.ResendVerificationOtp.DTOS;
using exam_system.Features.Identity.ResendVerificationOtp.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Email;
using MediatR;

namespace exam_system.Features.Identity.ResendVerificationOtp.Orchestrators
{
    public class ResendOtpOrchestratorHandler(
        IMediator mediator,
        IEmailService mail,
        ILogger<ResendOtpOrchestratorHandler> logger)
        : IRequestHandler<ResendOtpCommand, RequestResponse>
    {
        private const int MaxAttempts = 3;
        private const int TtlMinutes = 10;

        public async Task<RequestResponse> Handle(ResendOtpCommand request, CancellationToken ct)
        {
            var email = request.Email.Trim().ToUpperInvariant();


            var pending = await mediator.Send(new FindPendingUserQuery(email), ct);
            if (pending.StatusCode == 404)
                return RequestResponse.Ok();
            if (!pending.Success || pending.Data is not { } user)
            {
                logger.LogError("Pending-user lookup failed (status {StatusCode})", pending.StatusCode);
                return RequestResponse.Fail(500, Error("Could not process request, please try again later"));
            }

            RequestResponse<ReplacementOtpResult>? created = null;
            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                created = await mediator.Send(new CreateReplacementOtpCommand(email), ct);
                if (created.Success || created.StatusCode != 409)
                    break;
            }

            if (created is null || !created.Success || created.Data is not { } data)
            {

                return created is { StatusCode: 429 } or { StatusCode: 409 }
                    ? RequestResponse.Fail(created.StatusCode, created.Errors)
                    : RequestResponse.Fail(500, Error("Could not process request, please try again later"));
            }


            try
            {
                var html = OtpEmailTemplate.Verification(user.FullName, data.PlainCode, TtlMinutes);
                await mail.SendAsync(user.Email, user.FullName, "Verify your email", html, ct);
            }
            catch (Exception ex)
            {
            
                logger.LogError(ex, "Resend OTP email failed for {Email}", user.Email);
            }

            return RequestResponse.Ok();
        }

        private static Dictionary<string, string[]> Error(string message) => new() { ["otp"] = [message] };
    }
}
