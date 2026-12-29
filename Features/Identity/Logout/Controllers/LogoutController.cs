using exam_system.Features.Identity.Logout.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Identity.Logout.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class LogoutController(IMediator mediator) : ControllerBase
{
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var refreshToken = RefreshTokenCookie.Read(Request);

        var result = await mediator.Send(new LogoutCommand(refreshToken), ct);

        // the cookie is cleared in every case: the client should not keep a session it asked to end
        RefreshTokenCookie.Delete(Response);

        if (!result.Success)
        {
            var message = result.Errors?.Values.SelectMany(v => v).FirstOrDefault() ?? "Logout failed";
            return StatusCode(result.StatusCode,
                EndpointResponse.Fail(result.StatusCode, message, result.Errors));
        }

        return StatusCode(result.StatusCode,
            EndpointResponse.Ok(result.StatusCode, "Logged out successfully"));
    }
}