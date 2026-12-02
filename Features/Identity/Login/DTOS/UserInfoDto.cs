namespace exam_system.Features.Identity.Login.DTOS
{
    public record UserInfoDto(
        Guid Id,
        string Email,
        string FullName,
        string Role);
}
