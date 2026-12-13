using Microsoft.Extensions.Options;
using System.Text;

namespace exam_system.Features.Shared.TokenService
{
    public class JwtSettingsValidator : IValidateOptions<JwtSettings>
    {
        private const int MinKeyBytes = 32;

        public ValidateOptionsResult Validate(string? name, JwtSettings options)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(options.Key))
                failures.Add("Jwt:Key is missing. Provide it via user secrets (dotnet user-secrets set \"Jwt:Key\" \"<value>\") or the environment variable Jwt__Key.");
            else if (Encoding.UTF8.GetByteCount(options.Key) < MinKeyBytes)
                failures.Add($"Jwt:Key is too short: HS256 requires at least {MinKeyBytes} bytes (256 bits).");

            if (string.IsNullOrWhiteSpace(options.Issuer))
                failures.Add("Jwt:Issuer must not be empty.");

            if (string.IsNullOrWhiteSpace(options.Audience))
                failures.Add("Jwt:Audience must not be empty.");

            if (options.AccessTokenMinutes <= 0)
                failures.Add("Jwt:AccessTokenMinutes must be greater than zero.");

            if (options.RefreshTokenDays <= 0)
                failures.Add("Jwt:RefreshTokenDays must be greater than zero.");

            return failures.Count > 0
                ? ValidateOptionsResult.Fail(failures)
                : ValidateOptionsResult.Success;
        }
    }
}