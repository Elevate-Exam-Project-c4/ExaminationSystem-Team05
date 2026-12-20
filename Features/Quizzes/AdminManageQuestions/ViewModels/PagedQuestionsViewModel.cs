namespace exam_system.Features.Quizzes.AdminManageQuestions.ViewModels
{
    public record PagedQuestionsViewModel(
        IReadOnlyList<QuestionViewModel> Items,
        int TotalCount,
        int PageIndex,
        int PageSize,
        int TotalPages);
}
