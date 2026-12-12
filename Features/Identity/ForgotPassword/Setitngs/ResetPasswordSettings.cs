namespace exam_system.Features.Identity.ForgotPassword.Setitngs
{
    public static class ResetPasswordSettings
    {
        public const int OtpExpiryMinutes = 10;
        public static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(30);
        public const int MaxOtpAttempts = 5;
    }
}
