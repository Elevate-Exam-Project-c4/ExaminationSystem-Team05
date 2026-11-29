using exam_system.Common.Enums;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Diplomas;

namespace exam_system.Domain.Entities.Quizzes;

public class Quiz : BaseEntity
{
    public Guid DiplomaId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DurationMinutes { get; set; }
    public decimal PassScore { get; set; } = 60;
    public int? MaxAttempts { get; set; }
    public QuizStatus Status { get; set; } = QuizStatus.Draft;
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } 

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Diploma Diploma { get; set; } = null!;
    public ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
    public ICollection<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();
}