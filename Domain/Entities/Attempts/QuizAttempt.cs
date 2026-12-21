using exam_system.Common.Enums;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Attempts;

public class QuizAttempt : BaseEntity
{
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid StudentId { get; set; }
    public Guid QuizId { get; set; }
    public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;
    public DateTime StartTime { get; set; }
    public DateTime Deadline { get; set; }
    public int NavigationVersion { get; set; } = 0;
    public int CurrentQuestionIndex { get; set; } = 0;
    public DateTime? SubmittedAt { get; set; }
    public decimal? Score { get; set; }
    public bool? Passed { get; set; }
    public string QuizTitleSnapshot { get; set; } = string.Empty;
    public decimal PassScoreSnapshot { get; set; }
    public DateTime? QuizEndDateSnapshot { get; set; }
    public int? QuizDurationMinutesSnapshot { get; set; }
    public Quiz Quiz { get; set; } = null!;
    public ICollection<AttemptQuestion> Questions { get; set; } = new List<AttemptQuestion>();
    public ICollection<AttemptAnswer> Answers { get; set; } = new List<AttemptAnswer>();

    public static DateTime? CalculateReviewReleaseAt(DateTime? quizEndDate, int? durationMinutes)
        => quizEndDate.HasValue && durationMinutes.HasValue
            ? quizEndDate.Value.AddMinutes(durationMinutes.Value)
            : null;

    public static bool CanReleaseReview(AttemptStatus status, DateTime? reviewReleaseAt,
        DateTime nowUtc, bool hasUnfinalizedAttempts)
        => status != AttemptStatus.InProgress
            && reviewReleaseAt.HasValue
            && nowUtc >= reviewReleaseAt.Value
            && !hasUnfinalizedAttempts;
}
