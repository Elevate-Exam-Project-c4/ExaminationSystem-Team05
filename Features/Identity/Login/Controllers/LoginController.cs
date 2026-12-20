using exam_system.Features.Identity.Login.Commands;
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
        var result = await mediator.Send(new LoginOrchestrator(model.Email, model.Password), ct);

        if (!result.Success)
        {
            var message = result.Errors?.Values.SelectMany(v => v).FirstOrDefault() ?? "Login failed";
            return StatusCode(result.StatusCode,
                EndpointResponse.Fail(result.StatusCode, message, result.Errors));
        }

        var data = result.Data!;
        RefreshTokenCookie.Set(Response, data.RefreshToken, data.RefreshTokenExpiresAt);

        var dto = data.Response;
        var vm = new LoginResponseVM(
            dto.AccessToken,
            new UserInfoVM(dto.User.Id, dto.User.Email, dto.User.FullName, dto.User.Role),
            dto.ExpiresIn);

        return StatusCode(result.StatusCode,
            EndpointResponse<LoginResponseVM>.Ok(vm, result.StatusCode, "Login successful"));
    }
}