namespace exam_system.Features.Quizzes.AdminManageQuestions.DTO
{
    public class QuestionOptionFact
    {
        public Guid OptionId { get; set; }
        public bool OptionIsDeleted { get; set; }
        public string Text { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        public bool IsCorrect { get; set; }
    }
}
