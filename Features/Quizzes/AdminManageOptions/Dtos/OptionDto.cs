namespace exam_system.Features.Quizzes.AdminManageOptions.Dtos
{
    public class OptionDto
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty; // non-blank
    }
}
