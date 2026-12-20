
namespace exam_system.Features.Identity.RefreshToken.DTOS
{
    public sealed record AuthResult(
        string AccessToken,
        DateTime AccessTokenExpiresAt,
        string RefreshToken,
        DateTime RefreshTokenExpiresAt,
        UserDto User);

}
