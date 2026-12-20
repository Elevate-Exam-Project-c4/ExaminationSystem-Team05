namespace exam_system.Features.Quizzes.AdminManageQuestions.DTO
{
    public class QuestionDto
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UsageCount { get; set; }
        public bool IsConfigured { get; set; }

        public List<QuestionOptionFact> OptionFacts { get; set; } = new();
    }
}
