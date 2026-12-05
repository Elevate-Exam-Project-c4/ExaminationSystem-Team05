using exam_system.Features.Identity.VerifyEmailOtp;
using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Controllers;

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

        return result.Success
            ? Ok(result)
            : StatusCode(result.StatusCode, result);
    }
}