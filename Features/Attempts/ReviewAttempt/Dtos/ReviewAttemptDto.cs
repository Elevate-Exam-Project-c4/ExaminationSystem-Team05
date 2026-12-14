namespace exam_system.Features.Attempts.ReviewAttempt.Dtos
{
    public sealed record ReviewAttemptDto(
     Guid AttemptId,
     int TotalQuestions,
     int AnsweredCount,
     int UnansweredCount,
     IReadOnlyList<ReviewQuestionStatusDto> Questions);

    public sealed record ReviewQuestionStatusDto(
        int QuestionNumber,
        bool IsAnswered);
}
