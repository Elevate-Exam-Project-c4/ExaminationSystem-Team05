using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Shared.TokenService;
using exam_system.Persistence.DataAccess.Abstraction;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Features.Shared.RefreshTokenService
{
    public class RefreshTokenService( IOptions<JwtSettings> settings) : IRefreshTokenService
    {
        public RefreshTokenResult Generate()
        {
            var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var expiresAt = DateTime.UtcNow.AddDays(settings.Value.RefreshTokenDays);

            return new RefreshTokenResult(rawToken, expiresAt);
        }

<<<<<<< HEAD
        public string Hash(string rawToken) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
=======
        public string Hash(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
>>>>>>> origin/master
    }
}