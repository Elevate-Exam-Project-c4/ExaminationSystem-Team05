using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Quizzes;


public class QuizQuestion : BaseEntity
{
    public Guid QuizId { get; set; }
    public Guid QuestionId { get; set; }
    public int OrderIndex { get; set; }                        
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Quiz Quiz { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
