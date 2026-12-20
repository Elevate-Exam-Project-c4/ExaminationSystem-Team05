namespace exam_system.Features.Diplomas.BrowseDiplomas.DTOs
{
    public record BrowseDiplomasDTO(
        Guid Id,
        string Title,
        string Description,
        int PublishedQuizCount,
        int AttemptedQuizCount,
        int PassedQuizCount,
        bool IsCompleted,
        bool IsEnrolled
        );
}