namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS
{
    public sealed record ReadinessIssueDto
    {
        public Guid? QuestionId { get; init; }
        public Guid? ChoiceId { get; init; }
        public string Message { get; init; } = default!;
    }
}
