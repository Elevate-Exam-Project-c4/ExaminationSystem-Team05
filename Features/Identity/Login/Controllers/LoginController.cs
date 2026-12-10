using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Identity.Login.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.Login.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class LoginController(IMediator mediator) : ControllerBase
{
    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginViewModel model, CancellationToken ct)
    {
        var result = await mediator.Send(new LoginCommand(model.Email, model.Password), ct);

        if (!result.Success)
        {
            var message = result.Errors?.Values.SelectMany(v => v).FirstOrDefault() ?? "Login failed";
            return StatusCode(result.StatusCode,
                EndpointResponse.Fail(result.StatusCode, message, result.Errors));
        }

        var data = result.Data!;
        RefreshTokenCookie.Set(Response, data.RefreshToken, data.RefreshTokenExpiresAt);

        return StatusCode(result.StatusCode,
            EndpointResponse<LoginResponse>.Ok(data.Response, result.StatusCode, "Login successful"));
    }
}