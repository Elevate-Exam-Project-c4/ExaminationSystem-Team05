namespace exam_system.Features.Diplomas.BrowseDiplomas.ViewModels
{
    public record BrowseDiplomasViewModel(
        Guid Id,
        string Title,
        string Description,
        int PublishedQuizCount,
        int AttemptedQuizCount,
        int PassedQuizCount,
        bool IsCompleted,
        bool IsEnrolled);
}
