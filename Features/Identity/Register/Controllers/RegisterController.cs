using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Identity.Register.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Identity.Register.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class RegisterController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterViewModel viewModel, CancellationToken ct)
    {
        var command = new RegisterOrchestratorCommand(
            FullName: viewModel.FullName,
            Email: viewModel.Email,
            Password: viewModel.Password
        );

        var result = await mediator.Send(command, ct);

        if (!result.Success)
            return StatusCode(result.StatusCode,
                EndpointResponse.Fail(result.StatusCode, "Registration failed", result.Errors));

        var message = result.Data!.VerificationEmailSent
            ? "Account created. Check your email for the verification code."
            : "Account created, but the verification email could not be sent. Please request a new code.";

        return StatusCode(result.StatusCode,
            EndpointResponse<RegisterResponse>.Ok(result.Data!, result.StatusCode, message));
    }
}