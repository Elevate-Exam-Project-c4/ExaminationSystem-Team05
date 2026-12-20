namespace exam_system.Features.Attempts.GetAttemptResults.Dtos
{
    public class AttemptResultDto
    {
        public Guid AttemptId { get; set; }
        public string? Status { get; set; }
        public decimal Score { get; set; }
        public bool Passed { get; set; }
        public decimal? BestScore { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ReviewReleaseAt { get; set; }
        public bool IsReviewAvailable { get; set; }
        public IReadOnlyList<AttemptQuestionResultDto>? Questions { get; set; }
    }   
}
