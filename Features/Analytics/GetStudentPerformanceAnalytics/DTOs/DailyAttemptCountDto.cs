namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.DTOs
{
    public class DailyAttemptCountDto
    {
        public DateOnly Date { get; set; }

        public int AttemptCount { get; set; }
    }
}
