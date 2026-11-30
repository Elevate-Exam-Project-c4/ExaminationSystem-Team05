using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Shared;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Identity.Register.Controllers;

[ApiController]
[Route("api/auth")]
public class RegisterController(
    IMediator mediator,
    IValidator<RegisterOrchestratorCommand> validator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterOrchestratorCommand command, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(command, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(EndpointResponse.Fail(400, "Validation failed", errors));
        }

        var result = await mediator.Send(command, ct);

        if (!result.Success)
            return StatusCode(result.StatusCode,
                EndpointResponse.Fail(result.StatusCode, "Registration failed", result.Errors));

        return StatusCode(result.StatusCode,
            EndpointResponse<RegisterResponse>.Ok(
                result.Data!, result.StatusCode,
                "Account created. Check your email for the verification code."));
    }
}