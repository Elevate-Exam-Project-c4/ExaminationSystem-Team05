using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Shared.TokenService;
using exam_system.Persistence.DataAccess.Abstraction;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Features.Shared.RefreshTokenService
{
    public class RefreshTokenService(
        IGenericRepository<RefreshToken> refreshTokens,
        IOptions<JwtSettings> settings) : IRefreshTokenService
    {
        public RefreshTokenResult Generate()
        {
            var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var expiresAt = DateTime.UtcNow.AddDays(settings.Value.RefreshTokenDays);

            return new RefreshTokenResult(rawToken, expiresAt);
        }

        public string Hash(string rawToken) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

        public async Task<RefreshTokenResult> CreateAsync(Guid userId, CancellationToken ct = default)
        {
            var generated = Generate();

            await refreshTokens.AddAsync(new RefreshToken
            {
                UserId = userId,
                TokenHash = Hash(generated.Token),
                ExpiresAt = generated.ExpiresAt
            }, ct);

            return generated;
        }
    }
}