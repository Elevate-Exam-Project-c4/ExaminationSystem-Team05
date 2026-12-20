using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.RefreshToken.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class RefreshTokenController(IMediator mediator) : ControllerBase
{
    [HttpPost("refresh")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Refresh(CancellationToken ct)
    {
        var refreshToken = RefreshTokenCookie.Read(Request);
        if (refreshToken is null)
            return StatusCode(StatusCodes.Status401Unauthorized,
                EndpointResponse.Fail(StatusCodes.Status401Unauthorized, "Refresh token is invalid or expired."));

        var result = await mediator.Send(new RefreshTokenOrchestratorCommand(refreshToken), ct);

        if (!result.Success)
            return StatusCode(result.StatusCode,
                EndpointResponse.Fail(result.StatusCode, "Refresh failed", result.Errors));

        var data = result.Data!;
        RefreshTokenCookie.Set(Response, data.RefreshToken, data.RefreshTokenExpiresAt);

        return StatusCode(result.StatusCode,
            EndpointResponse<AuthResponse>.Ok(
                new AuthResponse(data.AccessToken, data.AccessTokenExpiresAt, data.User),
                result.StatusCode, "Token refreshed successfully"));
    }
}