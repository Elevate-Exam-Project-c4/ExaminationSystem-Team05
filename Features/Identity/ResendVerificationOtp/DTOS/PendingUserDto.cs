namespace exam_system.Features.Identity.ResendVerificationOtp.DTOS
{
    public sealed record PendingUserDto(      
    string Email,
    string FullName,
    string NormalizedEmail);
}
