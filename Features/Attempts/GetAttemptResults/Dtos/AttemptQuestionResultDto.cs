namespace exam_system.Features.Attempts.GetAttemptResults.Dtos
{
    public class AttemptQuestionResultDto
    {
        public int QuestionNumber { get; set; }
        public required string QuestionText { get; set; }
        public required IReadOnlyList<AttemptOptionResultDto> Options { get; set; }
        public Guid? SelectedOptionId { get; set; }
        public bool IsCorrect { get; set; }
        public Guid? CorrectOptionId { get; set; }
        public string? Explanation { get; set; }
    }
}
