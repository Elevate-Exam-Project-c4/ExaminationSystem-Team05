namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO
{
    public class QuizQuestionConfigurationDto
    {
        public Guid QuizId { get; set; }
        public ICollection<QuizQuestionDto> Questions { get; set; } = new List<QuizQuestionDto>();
    }
}
