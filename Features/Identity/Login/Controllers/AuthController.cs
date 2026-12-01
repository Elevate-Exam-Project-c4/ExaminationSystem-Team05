using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Token;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Login.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IMediator mediator, IOptions<JwtSettings> jwt) : ControllerBase
    {
        public const string RefreshCookieName = "refreshToken";

        [HttpPost("login")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
        {
            var result = await mediator.Send(command, ct);

            if (!result.Success)
            {
                var message = result.Errors?.Values.SelectMany(v => v).FirstOrDefault() ?? "Login failed";
                return StatusCode(result.StatusCode,
                    EndpointResponse.Fail(result.StatusCode, message, result.Errors));
            }

            Response.Cookies.Append(RefreshCookieName, result.Data!.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/api/auth", 
                Expires = DateTimeOffset.UtcNow.AddDays(jwt.Value.RefreshTokenDays)
            });

            return Ok(EndpointResponse<LoginResponse>.Ok(result.Data.Response, 200, "Login successful"));
        }
    }
}