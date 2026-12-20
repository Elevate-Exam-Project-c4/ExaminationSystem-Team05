namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO
{
    public class QuizQuestionDto
    {
        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
    }
}
