namespace exam_system.Features.Identity.Register.DTOs;

public record RegisterResponse(
    Guid UserId,
    string Email,
    string FullName,
    string AccountStatus,
    bool VerificationEmailSent);
