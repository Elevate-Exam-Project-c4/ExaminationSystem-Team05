using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Identity.Login.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Token;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Login.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        public const string RefreshCookieName = "refreshToken";

        [AllowAnonymous]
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

            Response.Cookies.Append(RefreshCookieName, result.Data!.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/api/auth",
                Expires = new DateTimeOffset(DateTime.SpecifyKind(result.Data.RefreshTokenExpiresAt, DateTimeKind.Utc))
            });

            return Ok(EndpointResponse<LoginResponse>.Ok(result.Data.Response, 200, "Login successful"));
        }
    }
}