namespace exam_system.Features.Identity.ForgotPassword.DTOS
{
    public sealed record ResetEligibleUserDto(string Email, string FullName, Guid UserId);

}
