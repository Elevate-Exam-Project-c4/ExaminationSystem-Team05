namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels
{
    public record ReplaceQuestionOptionsRequestViewModel(IReadOnlyList<ReplaceQuestionOptionViewModel>? Options);

    public record ReplaceQuestionOptionViewModel(Guid OptionId,int OrderIndex,bool IsCorrect);
}
