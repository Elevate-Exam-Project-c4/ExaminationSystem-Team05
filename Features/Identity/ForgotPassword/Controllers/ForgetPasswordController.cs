using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Identity.ForgotPassword.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.ForgotPassword.Controllers;


[EnableRateLimiting("auth")]
[ApiController]
[Route("api/auth")]

public class ForgotPasswordController(IMediator mediator) : ControllerBase
{
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgetPasswordVM request,
        CancellationToken ct)
    {
        var result = await mediator.Send(new ForgetPasswordOrchestrator(request.Email), ct);

        return StatusCode(result.StatusCode, result.Success
            ? EndpointResponse<ForgotPasswordResponse>.Ok(
                result.Data!, result.StatusCode, "Request processed.")
            : EndpointResponse<ForgotPasswordResponse>.Fail(
                result.StatusCode, "Invalid request.", result.Errors));
    }

    [HttpPost("resend-reset-code")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendResetCode(
        [FromBody] ForgetPasswordVM request,
        CancellationToken ct)
    {
        var result = await mediator.Send(new ForgetPasswordOrchestrator(request.Email), ct);

        return StatusCode(result.StatusCode, result.Success
            ? EndpointResponse<ForgotPasswordResponse>.Ok(
                result.Data!, result.StatusCode, "Request processed.")
            : EndpointResponse<ForgotPasswordResponse>.Fail(
                result.StatusCode, "Invalid request.", result.Errors));
    }

    [HttpPost("verify-reset-code")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyResetCode(
        [FromBody] VerifyOtpVm request,
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new VerifyResetCodeOrchestrator(request.Email, request.Code), ct);

        return StatusCode(result.StatusCode, result.Success
            ? EndpointResponse<VerifyResetCodeResponseVm>.Ok(
                new VerifyResetCodeResponseVm(result.Data!.ResetToken),
                result.StatusCode, "Code verified.")
            : EndpointResponse<VerifyResetCodeResponseVm>.Fail(
                result.StatusCode, "Verification failed.", result.Errors));
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordVm request,
        CancellationToken ct)
    {
        var result = await mediator.Send(new ResetPasswordOrchestrator(
            request.Email,
            request.ResetToken,
            request.NewPassword,
            request.ConfirmPassword), ct);

        return StatusCode(result.StatusCode, result.Success
            ? EndpointResponse.Ok(result.StatusCode, "Password reset successfully.")
            : EndpointResponse.Fail(result.StatusCode, "Password reset failed.", result.Errors));
    }
}