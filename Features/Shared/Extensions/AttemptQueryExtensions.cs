using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;

namespace exam_system.Features.Shared.Extensions;

public static class AttemptQueryExtensions
{
    public static IQueryable<QuizAttempt> WithFinalizedScore(this IQueryable<QuizAttempt> attempts)
        => attempts.Where(a => !a.IsDeleted && a.Status != AttemptStatus.InProgress && a.Score.HasValue);

    public static IQueryable<QuizAttempt> InProgress(this IQueryable<QuizAttempt> attempts)
        => attempts.Where(a => !a.IsDeleted && a.Status == AttemptStatus.InProgress);
}
