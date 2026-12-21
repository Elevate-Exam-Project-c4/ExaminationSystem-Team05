using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

internal sealed class UnpublishQuizCommandHandler(IGenericRepository<Quiz> quizRepo)
    : IRequestHandler<UnpublishQuizCommand, RequestResponse<QuizUnpublishStateDto>>
{
    public async Task<RequestResponse<QuizUnpublishStateDto>> Handle(
        UnpublishQuizCommand request, CancellationToken cancellationToken)
    {
        var quizzes = quizRepo.GetAll()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted);

        var state = await quizzes.Select(q => new
        {
            q.Status,
            InProgressAttempts = q.Attempts
                .Where(a => !a.IsDeleted && a.Status == AttemptStatus.InProgress)
                .Select(a => new { a.Id, a.Deadline }).ToList()
        }).SingleOrDefaultAsync(cancellationToken);

        if (state is null)
            return RequestResponse<QuizUnpublishStateDto>.Fail(404, new Dictionary<string, string[]>
            {
                [nameof(request.QuizId)] = ["Quiz or diploma not found."]
            });

        if (state.Status == QuizStatus.Draft)
            return RequestResponse<QuizUnpublishStateDto>.Ok(new(QuizStatus.Draft, []));

        // Recheck after the outer orchestrator has finalized expired attempts.
        var now = DateTime.UtcNow;
        var expiredIds = state.InProgressAttempts.Where(a => a.Deadline <= now)
            .OrderBy(a => a.Deadline).ThenBy(a => a.Id).Select(a => a.Id).ToList();

        if (expiredIds.Count > 0)
            return new RequestResponse<QuizUnpublishStateDto>
            {
                Success = false,
                StatusCode = 409,
                Data = new(QuizStatus.Published, expiredIds),
                Errors = new Dictionary<string, string[]>
                {
                    [nameof(request.QuizId)] = ["Expired attempts must be finalized before unpublishing."]
                }
            };

        if (state.InProgressAttempts.Count > 0)
            return RequestResponse<QuizUnpublishStateDto>.Fail(409, new Dictionary<string, string[]>
            {
                [nameof(request.QuizId)] = ["Quiz has an active attempt and cannot be unpublished."]
            });

        var quiz = await quizzes.AsTracking().SingleAsync(cancellationToken);
        quiz.Status = QuizStatus.Draft;
        // Keep PublishedAt to preserve the previously-published schedule guard.
        quiz.UpdatedAt = now;

        return RequestResponse<QuizUnpublishStateDto>.Ok(new(QuizStatus.Draft, []));
    }
}
