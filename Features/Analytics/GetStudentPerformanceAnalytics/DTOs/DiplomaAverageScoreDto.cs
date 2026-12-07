namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.DTOs
{
    public class DiplomaAverageScoreDto
    {
        public Guid DiplomaId { get; set; }

        public string DiplomaName { get; set; }

        public double AverageScore { get; set; }

        public int FinalizedAttemptsCount { get; set; }
    }
}
