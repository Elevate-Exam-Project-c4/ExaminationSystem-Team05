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

        // idempotent: the cookie is always cleared, even if the token was already revoked
        RefreshTokenCookie.Delete(Response);

        return StatusCode(result.StatusCode,
            EndpointResponse.Ok(result.StatusCode, "Logged out successfully"));
    }
}