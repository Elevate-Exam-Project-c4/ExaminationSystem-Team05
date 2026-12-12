namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.ViewModels
{
    public record ConfigureQuizQuestionsRequestViewModel(IReadOnlyList<ConfigureQuizQuestionItemViewModel>? Questions);
    public record ConfigureQuizQuestionItemViewModel(Guid QuestionId, int OrderIndex);
}
