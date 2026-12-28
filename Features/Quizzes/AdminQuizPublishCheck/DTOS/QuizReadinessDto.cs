using exam_system.Common.Enums;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS
{
    public sealed record QuizReadinessDto
    {
        public Guid QuizId { get; init; }
        public string Title { get; init; } = default!;
        public QuizStatus Status { get; init; }
        public bool IsReady { get; init; }
        public int PassedCount { get; init; }
        public int FailedCount { get; init; }
        public IReadOnlyList<ReadinessCheckDto> Checks { get; init; } = [];
    }
}
