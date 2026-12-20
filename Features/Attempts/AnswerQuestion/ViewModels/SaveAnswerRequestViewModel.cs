namespace exam_system.Features.Attempts.AnswerQuestion.ViewModels
{
    public record SaveAnswerRequestViewModel(
        Guid QuestionId,
        Guid? SelectedOptionId,
        int? ExpectedNavigationVersion,
        DateTime? ExpectedAnsweredAt);
}
