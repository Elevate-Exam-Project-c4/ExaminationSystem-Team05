namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.DTOs
{
    public class StudentPerformanceAnalyticsDto
    {
        public List<DiplomaAverageScoreDto> AverageScoresByDiploma
        {
            get; set;
        } = new();

        public List<DailyAttemptCountDto> DailyAttemptCounts
        {
            get; set;
        }
    }
}
