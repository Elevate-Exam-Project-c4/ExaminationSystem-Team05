using Azure.Core;
using exam_system.Domain.Entities.Identity;

namespace exam_system.Features.Identity.RefreshToken.DTOS
{
    public sealed record AuthResult(
        string AccessToken,
        DateTime AccessTokenExpiresAt,
        string RefreshToken,
        DateTime RefreshTokenExpiresAt,
        UserDto User);

}
