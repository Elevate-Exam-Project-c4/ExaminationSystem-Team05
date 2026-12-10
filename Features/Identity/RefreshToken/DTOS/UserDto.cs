namespace exam_system.Features.Identity.RefreshToken.DTOS
{
    public sealed record UserDto(Guid Id, string FullName, string Email, string Role);
}
