namespace exam_system.Features.Quizzes.AdminManageQuestions.ViewModels
{
    public record QuestionViewModel(
        Guid Id,
        string Text,
        string? Explanation,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        int UsageCount,
        bool IsConfigured);
}
