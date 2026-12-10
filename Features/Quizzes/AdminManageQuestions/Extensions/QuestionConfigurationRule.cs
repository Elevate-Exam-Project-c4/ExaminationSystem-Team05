using exam_system.Features.Quizzes.AdminManageQuestions.DTO;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Extensions
{
    public static class QuestionConfigurationRule
    {
        public static bool IsConfigured(IReadOnlyCollection<QuestionOptionFact> links) =>
            links.Count >= 2
            && links.All(x => !x.OptionIsDeleted && !string.IsNullOrWhiteSpace(x.Text))
            && links.Select(x => x.OptionId).Distinct().Count() == links.Count
            && links.Select(x => x.Text.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase).Count() == links.Count
            && links.All(x => x.OrderIndex >= 0)
            && links.Select(x => x.OrderIndex).Distinct().Count() == links.Count
            && links.Count(x => x.IsCorrect) == 1;
    }
}
