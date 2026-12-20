namespace exam_system.Features.Shared.OTP;

public interface IOtpService
{
    string GenerateCode();
    string HashCode(string normalizedEmail, string code);
}