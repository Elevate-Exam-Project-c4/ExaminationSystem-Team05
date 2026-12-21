namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;

public sealed class QuestionReadinessDto
{
    public Guid Id { get; init; }
    public string Text { get; init; } = string.Empty;
    public bool IsDeleted { get; init; }            
    public List<QuestionOptionReadinessDto> QuestionOptions { get; init; } = [];
}