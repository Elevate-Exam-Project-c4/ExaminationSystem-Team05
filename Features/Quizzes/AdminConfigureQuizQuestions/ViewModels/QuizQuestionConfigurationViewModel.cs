namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.ViewModels
{
    public class QuizQuestionViewModel
    {
        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
    }

    public class QuizQuestionConfigurationViewModel
    {
        public Guid QuizId { get; set; }
        public ICollection<QuizQuestionViewModel> Questions { get; set; } = new List<QuizQuestionViewModel>();
    }
}
