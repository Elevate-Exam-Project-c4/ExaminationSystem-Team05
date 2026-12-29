namespace exam_system.Features.Identity.Login.DTOS
{
    public record LoginSessionResult(Guid UserId, string Email, string FullName, string Role);
}
