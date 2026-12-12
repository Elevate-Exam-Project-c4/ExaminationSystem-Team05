using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace exam_system.Features.Identity.ForgotPassword.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ForgotPasswordController(IMediator mediator) : ControllerBase
{


    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgetPasswordVM request,
        CancellationToken ct)
    {
        var result = await mediator.Send(new ForgetPasswordOrchestrator(request.Email), ct);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("resend-reset-code")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendResetCode(
    [FromBody] ForgetPasswordVM request,
    CancellationToken ct)
    {
        var result = await mediator.Send(new ForgetPasswordOrchestrator(request.Email), ct);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(
    [FromBody] ResetPasswordCommand command,
    CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("verify-reset-code")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyResetCode(
    [FromBody] VerifyOtpVm request,
    CancellationToken ct)
    {
        var result = await mediator.Send(
           new VerifyOtpCommand(request.Email, request.Code), ct);
        return StatusCode(result.StatusCode, result);
    }
}