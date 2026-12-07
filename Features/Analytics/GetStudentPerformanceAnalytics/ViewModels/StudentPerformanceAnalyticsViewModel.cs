namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.ViewModels
{
    public class StudentPerformanceAnalyticsViewModel
    {
        public List<DiplomaAverageScoreViewModel> AverageScoresByDiploma
        {
            get; set;
        } = new();

        public List<DailyAttemptCountViewModel> DailyAttemptCounts
        {
            get; set;
        } = new();
    }
}
