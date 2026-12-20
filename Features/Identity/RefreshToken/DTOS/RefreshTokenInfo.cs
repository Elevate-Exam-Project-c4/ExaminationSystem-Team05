namespace exam_system.Features.Identity.RefreshToken.DTOS
{
    public sealed record RefreshTokenInfo(
        Guid Id, Guid UserId, bool IsUsed, bool IsRevoked, DateTime ExpiresAt);
}
