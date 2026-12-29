namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS
{
    public sealed record ReadinessCheckDto
    {
        public string Code { get; init; } = default!;
        public string Title { get; init; } = default!;

        // computed
        public bool Passed => Issues.Count == 0;
        public IReadOnlyList<ReadinessIssueDto> Issues { get; init; } = [];
    }
}
