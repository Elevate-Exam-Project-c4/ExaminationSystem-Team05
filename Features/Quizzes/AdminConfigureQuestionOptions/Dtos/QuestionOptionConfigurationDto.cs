namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos
{
    public class QuestionOptionConfigurationDto
    {
        public Guid QuestionId { get; set; }
        public ICollection<QuestionOptionDto> Options { get; set; } = new List<QuestionOptionDto>();
    }
}
