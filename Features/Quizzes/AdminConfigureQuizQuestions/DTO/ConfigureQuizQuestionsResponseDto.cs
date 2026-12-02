namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO
{
    public class ConfigureQuizQuestionsResponseDto
    {
        public Guid QuizId { get; set; }
        public int ConfiguredQuestionsCount { get; set; }
        public List<QuizQuestionItemDto> Questions { get; set; } = new();
    }
}
