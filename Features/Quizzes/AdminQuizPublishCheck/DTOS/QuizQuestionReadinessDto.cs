namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;

public sealed class QuizQuestionReadinessDto
{
    public Guid Id { get; init; }
    public Guid QuizId { get; init; }
    public Guid QuestionId { get; init; }
    public int OrderIndex { get; init; }
    public bool IsDeleted { get; init; }             
    public QuestionReadinessDto Question { get; init; } = default!;
}