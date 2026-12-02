namespace exam_system.Features.Identity.Login.DTOS
{
    public record RefreshTokenResult(string Token, DateTime ExpiresAt);
}
