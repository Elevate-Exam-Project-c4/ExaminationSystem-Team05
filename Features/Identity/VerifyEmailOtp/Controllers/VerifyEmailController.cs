using exam_system.Features.Identity.VerifyEmailOtp;
using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.VerifyEmailOtp.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class VerifyEmailOtpController(IMediator mediator) : ControllerBase
{
    [HttpPost("verify-email-otp")]
    [EnableRateLimiting("auth")]

    public async Task<IActionResult> VerifyEmailOtp(
        [FromBody] VerifyEmailViewModel request,
        CancellationToken ct)
    {
        var result = await mediator.Send(new VerifyEmailOtpCommand(request.Email, request.Otp), ct);

        if (!result.Success)
            return StatusCode(result.StatusCode,
                EndpointResponse.Fail(result.StatusCode, "Verification failed", result.Errors));

        return StatusCode(result.StatusCode,
            EndpointResponse.Ok(result.StatusCode, "Email verification completed."));
    }
}