namespace exam_system.Features.Identity.RefreshToken.DTOS
{
    public sealed record AuthResponse(
        string AccessToken,
        DateTime AccessTokenExpiresAt,
        UserDto User);
}
