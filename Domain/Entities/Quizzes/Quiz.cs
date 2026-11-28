using exam_system.Common.Enums;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Diplomas;

namespace exam_system.Domain.Entities.Quizzes;

public class Quiz : BaseEntity
{
   

    public Guid DiplomaId { get; set; }
    public string Title { get; set; } = string.Empty;          // max 200
    public string? Instructions { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }                      // > StartDate
    public int DurationMinutes { get; set; }                   // > 0
    public decimal PassScore { get; set; } = 60;               // 0-100, decimal(5,2)
    public int? MaxAttempts { get; set; }                      // null = unlimited
    public QuizStatus Status { get; set; } = QuizStatus.Draft;
    public DateTime? PublishedAt { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Diploma Diploma { get; set; } = null!;
    public ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
    public ICollection<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();
}
