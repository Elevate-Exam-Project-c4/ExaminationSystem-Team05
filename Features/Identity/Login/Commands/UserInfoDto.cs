namespace exam_system.Features.Identity.Login.Commands
{
    public record UserInfoDto(
        Guid Id,
        string Email,
        string FullName,
        string Role);
}
