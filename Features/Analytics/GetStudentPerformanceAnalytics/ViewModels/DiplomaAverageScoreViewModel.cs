namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.ViewModels
{
    public class DiplomaAverageScoreViewModel
    {
        public Guid DiplomaId { get; set; }

        public string DiplomaName { get; set; }

        public double AverageScore { get; set; }

        public int FinalizedAttemptsCount { get; set; }
    }
}
