namespace exam_system.Features.Attempts.GetAttemptResults.Dtos
{
    public class AttemptOptionResultDto
    {
        public Guid OptionId { get; set; }
        public required string Text { get; set; }
        public bool IsCorrect { get; set; }
    }
}
