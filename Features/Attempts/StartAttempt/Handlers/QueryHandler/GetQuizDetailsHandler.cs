using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared;
using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.QueryHandler;

public class GetQuizDetailsHandler(
    IGenericRepository<Quiz> quizzes, IGenericRepository<QuizAttempt> attempts, IMediator mediator)
    : IRequestHandler<GetQuizDetailsQuery, RequestResponse<QuizDetailsDto>>
{
    public async Task<RequestResponse<QuizDetailsDto>> Handle(GetQuizDetailsQuery r, CancellationToken ct)
    {
        var studentId = await mediator.Send(new GetStudentIdForQuizAttemptQuery(), ct);
        if (studentId is null || studentId == Guid.Empty)
            return RequestResponse<QuizDetailsDto>.Fail(401);

        var q = await quizzes.GetAll()
            .Where(x => x.Id == r.QuizId && !x.IsDeleted && x.Status == QuizStatus.Published)
            .Select(x => new
            {
                x.Title, x.Instructions, x.StartDate, x.EndDate, x.DurationMinutes, x.PassScore, x.MaxAttempts,
                QuestionCount = x.QuizQuestions.Count(qq => !qq.IsDeleted && !qq.Question.IsDeleted)
            })
            .FirstOrDefaultAsync(ct);
        if (q is null)
            return RequestResponse<QuizDetailsDto>.Fail(404);

        int? remaining = null;
        if (q.MaxAttempts is int max)
        {
            // An expired attempt counts as used even before it is finalized; this read writes nothing.
            var now = DateTime.UtcNow;
            var used = await attempts.GetAll().CountAsync(a => a.StudentId == studentId && a.QuizId == r.QuizId
                && !a.IsDeleted && (a.Status != AttemptStatus.InProgress || a.Deadline <= now), ct);
            remaining = Math.Max(0, max - used);
        }

        return RequestResponse<QuizDetailsDto>.Ok(new(r.QuizId, q.Title, q.Instructions,
            DateTime.SpecifyKind(q.StartDate, DateTimeKind.Utc), DateTime.SpecifyKind(q.EndDate, DateTimeKind.Utc),
            q.DurationMinutes, q.QuestionCount, q.PassScore, q.MaxAttempts, remaining), 200);
    }
}
