namespace exam_system.Features.Identity.Login.DTOS
{
    public record LoginResult(LoginResponse Response, string RefreshToken, DateTime RefreshTokenExpiresAt);
}
