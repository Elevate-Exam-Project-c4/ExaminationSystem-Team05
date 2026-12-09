using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Identity.ResendVerificationOtp.Controllers;

[ApiController]
[Route("api/auth")]
public class ResendOtpController(IMediator mediator) : ControllerBase
{
    public sealed record ResendOtpRequest(string Email);

    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp([FromBody] ResendOtpRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ResendOtpCommand(request.Email), ct);

        if (result.Success)
        {

            return Ok(new
            {
                message = "If the email is registered and pending verification, a new code has been sent."
            });
        }

        if (result.StatusCode == StatusCodes.Status429TooManyRequests)
        {
            if (result.Errors is not null
                && result.Errors.TryGetValue("RetryAfterSeconds", out var values)
                && int.TryParse(values.FirstOrDefault(), out var seconds))
            {
                Response.Headers.RetryAfter = seconds.ToString();
            }

            return StatusCode(StatusCodes.Status429TooManyRequests, result.Errors);
        }

        return StatusCode(result.StatusCode, result.Errors);
    }
}