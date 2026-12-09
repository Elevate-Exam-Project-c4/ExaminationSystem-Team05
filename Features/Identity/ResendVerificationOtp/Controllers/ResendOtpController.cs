using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using exam_system.Features.Identity.ResendVerificationOtp.ViewModel;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public class ResendOtpController(IMediator mediator) : ControllerBase
{
    [HttpPost("resend-otp")]
    [EnableRateLimiting("auth")] 
    public async Task<IActionResult> Resend(
        [FromBody] ResendOtpRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ResendOtpCommand(request.Email), ct);

        if (result.Success)
            return Ok(EndpointResponse.Ok(200,
                "If the email is registered and pending verification, a new code has been sent."));

        if (result.StatusCode == 429
            && result.Errors?.TryGetValue("RetryAfterSeconds", out var values) == true
            && values.Length > 0)
            Response.Headers.RetryAfter = values[0];

        return StatusCode(result.StatusCode,
            EndpointResponse.Fail(result.StatusCode, "Request failed", result.Errors));
    }
}