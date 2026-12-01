namespace exam_system.Features.Identity.Login.Commands
{
    public record LoginResult(LoginResponse Response, string RefreshToken);
}
