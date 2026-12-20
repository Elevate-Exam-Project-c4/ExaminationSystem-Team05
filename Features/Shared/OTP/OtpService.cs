using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Shared.OTP;

public class OtpService : IOtpService
{
    private readonly byte[] _key;

    public OtpService(IOptions<OtpSettings> options)
    {
        var secret = options.Value.HmacSecret;

        if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
            throw new InvalidOperationException("Otp:HmacSecret must be configured (32+ characters).");

        _key = Encoding.UTF8.GetBytes(secret);
    }

    public string GenerateCode()
        => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    public string HashCode(string normalizedEmail, string code)
    {
        // Combines the normalized email and code into one string, then converts it to bytes
        var data = Encoding.UTF8.GetBytes($"{normalizedEmail}:{code}");
        // Computes the HMAC-SHA256 hash with the secret key and returns it as a hexadecimal string
        return Convert.ToHexString(HMACSHA256.HashData(_key, data));
    }
}