namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels
{
    public class QuestionOptionViewModel
    {
        public Guid OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
    }
}
