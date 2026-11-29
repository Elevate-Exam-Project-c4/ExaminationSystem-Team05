using exam_system.Common.Enums;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Attempts;

public class QuizAttempt : BaseEntity
{
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid StudentId { get; set; }                        // FK -> Users.Id
    public Guid QuizId { get; set; }
    public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;
    public DateTime StartTime { get; set; }
    public DateTime Deadline { get; set; }                     // StartTime + DurationMinutes
    public int NavigationVersion { get; set; }
    public int CurrentQuestionIndex { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public decimal? Score { get; set; }                        // decimal(5,2)
    public bool? Passed { get; set; }
    public string QuizTitleSnapshot { get; set; } = string.Empty;   // max 200
    public decimal PassScoreSnapshot { get; set; }                  // decimal(5,2)

    public Quiz Quiz { get; set; } = null!;
    public ICollection<AttemptQuestion> Questions { get; set; } = new List<AttemptQuestion>();
    public ICollection<AttemptAnswer> Answers { get; set; } = new List<AttemptAnswer>();
}
