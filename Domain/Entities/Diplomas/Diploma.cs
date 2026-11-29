using exam_system.Domain.Common;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Diplomas;

public class Diploma : BaseEntity
{
    public bool IsDeleted { get; set; }=false;
    public DateTime? DeletedAt { get; set; }
    public string Title { get; set; } = default!;       
    public string? Description { get; set; }                   
    public ICollection<Enrollment> Enrollments { get; set; } =[];
    public ICollection<Quiz> Quizzes { get; set; } =[];
}

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } 

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
