namespace exam_system.Features.Identity.RefreshToken.DTOS
{
    public sealed record RotatedTokensResult(
        string AccessToken,
        DateTime AccessTokenExpiresAt,
        string RefreshToken,
        DateTime RefreshTokenExpiresAt);
}
