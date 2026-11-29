using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Diplomas;

public class Enrollment : BaseEntity
{
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid StudentId { get; set; }                        
    public Guid DiplomaId { get; set; }                        
    public DateTime EnrolledAt { get; set; }
    public Diploma Diploma { get; set; } = default!;
}

    public Guid StudentId { get; set; }
    public Guid DiplomaId { get; set; }
    public DateTime EnrolledAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }

    public Diploma Diploma { get; set; } = null!;
}
