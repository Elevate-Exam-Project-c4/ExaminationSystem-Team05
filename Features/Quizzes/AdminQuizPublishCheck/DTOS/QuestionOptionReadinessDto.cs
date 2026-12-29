namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;

public sealed class QuestionOptionReadinessDto
{
    public Guid QuestionId { get; init; }
    public Guid OptionId { get; init; }
    public int OrderIndex { get; init; }
    public bool IsCorrect { get; init; }
    public bool IsDeleted { get; init; }          
    public OptionReadinessDto Option { get; init; } = default!;
}