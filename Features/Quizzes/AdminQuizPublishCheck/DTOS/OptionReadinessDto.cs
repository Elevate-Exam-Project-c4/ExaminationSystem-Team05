namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;

public sealed class OptionReadinessDto
{
    public Guid Id { get; init; }
    public string Text { get; init; } = string.Empty;
    public bool IsDeleted { get; init; }            
}