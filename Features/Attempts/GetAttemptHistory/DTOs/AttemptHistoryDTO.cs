namespace exam_system.Features.Attempts.GetAttemptHistory.DTOs
{
    public class AttemptHistoryDTO
    {
        public Guid AttemptId { get; set; }

        public Guid QuizId { get; set; }

        public string QuizTitle { get; set; } = string.Empty;

        public Guid DiplomaId { get; set; }

        public string DiplomaTitle { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public decimal? Score { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public decimal? BestScore { get; set; }

        public bool? Passed { get; set; }

        public bool CanReview { get; set; }

        public bool CanResume { get; set; }

        public DateTime? ReviewReleaseAt { get; set; }
    }
}
