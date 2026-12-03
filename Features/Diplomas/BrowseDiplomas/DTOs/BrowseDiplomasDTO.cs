// DTOs
namespace exam_system.Features.Diplomas.BrowseDiplomas.DTOs
{
    public sealed record BrowseDiplomasDTO(
        Guid Id,
        string Title,
        string Description,
        int PublishedQuizCount,
        int AttemptedQuizCount,
        int PassedQuizCount,
        bool IsCompleted
        );
}