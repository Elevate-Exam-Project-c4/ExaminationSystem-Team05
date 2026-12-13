namespace exam_system.Features.Identity.ForgotPassword.ViewModels
{
    public record ResetPasswordVm(
        string Email,
        string ResetToken,
        string NewPassword,
        string ConfirmPassword);
}
