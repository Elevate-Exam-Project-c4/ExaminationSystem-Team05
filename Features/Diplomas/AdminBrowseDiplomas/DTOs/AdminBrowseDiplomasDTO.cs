namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOS
{
    public sealed record AdminBrowseDiplomaDto(
        Guid Id,
        string Title,
        string? Description
        );
}
