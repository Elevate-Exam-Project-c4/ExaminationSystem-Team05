namespace exam_system.Features.Shared.OTP;

public class OtpSettings
{
    public const string SectionName = "Otp";
    public string HmacSecret { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 10;
}