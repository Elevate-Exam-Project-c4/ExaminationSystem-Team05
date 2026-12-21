using exam_system.Common.Enums;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;

public sealed class QuizReadinessDataDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public QuizStatus Status { get; init; }          
    public DateTime? StartDate { get; init; }        
    public DateTime? EndDate { get; init; }
    public int DurationMinutes { get; init; }
    public decimal PassScore { get; init; }
    public int? MaxAttempts { get; init; }
    public List<QuizQuestionReadinessDto> QuizQuestions { get; init; } = [];
}