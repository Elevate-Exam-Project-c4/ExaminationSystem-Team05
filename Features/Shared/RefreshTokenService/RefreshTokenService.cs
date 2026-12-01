using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared.Token;
using exam_system.Persistence.Context;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Features.Shared.RefreshTokenService
{
    public class RefreshTokenService(AppDbContext db, IOptions<JwtSettings> settings) : IRefreshTokenService
    {
        public async Task<string> CreateAsync(Guid userId, CancellationToken ct = default)
        {
            var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            db.RefreshTokens.Add(new RefreshToken
            {
                UserId = userId,
                TokenHash = Hash(rawToken),
                ExpiresAt = DateTime.UtcNow.AddDays(settings.Value.RefreshTokenDays)
            });

            await db.SaveChangesAsync(ct);
            return rawToken;
        }

        public static string Hash(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}