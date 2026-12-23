using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

internal sealed class UnpublishQuizCommandHandler(IGenericRepository<Quiz> quizRepo)
    : IRequestHandler<UnpublishQuizCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        UnpublishQuizCommand request, CancellationToken cancellationToken)
    {
        var quizzes = quizRepo.GetAll()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted);

        var state = await quizzes.Select(q => new
        {
            q.Status,
            InProgressDeadlines = q.Attempts
                .Where(a => !a.IsDeleted && a.Status == AttemptStatus.InProgress)
                .Select(a => a.Deadline).ToList()
        }).SingleOrDefaultAsync(cancellationToken);

        if (state is null)
            return RequestResponse<Guid>.Fail(404, new Dictionary<string, string[]>
            {
                [nameof(request.QuizId)] = ["Quiz or diploma not found."]
            });

        if (state.Status == QuizStatus.Draft)
            return RequestResponse<Guid>.Ok(request.QuizId);

        // Recheck after the outer orchestrator has finalized expired attempts.
        var now = DateTime.UtcNow;
        if (state.InProgressDeadlines.Any(deadline => deadline <= now))
            return RequestResponse<Guid>.Fail(409, new Dictionary<string, string[]>
            {
                [UnpublishQuizCommand.ExpiredAttemptsConflict] =
                    ["Expired attempts must be finalized before unpublishing."]
            });

        if (state.InProgressDeadlines.Count > 0)
            return RequestResponse<Guid>.Fail(409, new Dictionary<string, string[]>
            {
                [nameof(request.QuizId)] = ["Quiz has an active attempt and cannot be unpublished."]
            });

        var quiz = await quizzes.AsTracking().SingleAsync(cancellationToken);
        quiz.Status = QuizStatus.Draft;
        // Keep PublishedAt to preserve the previously-published schedule guard.
        quiz.UpdatedAt = now;

        return RequestResponse<Guid>.Ok(request.QuizId);
    }
}
