using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.QueryHandler;

public class GetFirstQuestionHandler(IGenericRepository<QuizAttempt> attempts, IMediator mediator)
    : IRequestHandler<GetFirstQuestionQuery, RequestResponse<FirstQuestionDto>>
{
    public async Task<RequestResponse<FirstQuestionDto>> Handle(GetFirstQuestionQuery r, CancellationToken ct)
    {
        var studentId = await mediator.Send(new GetStudentIdForQuizAttemptQuery(), ct);
        if (studentId is null || studentId == Guid.Empty)
            return RequestResponse<FirstQuestionDto>.Fail(401);

        var a = await attempts.GetAll()
            .Where(x => x.Id == r.AttemptId && x.StudentId == studentId && !x.IsDeleted)
            .Select(x => new
            {
                x.QuizId, x.QuizTitleSnapshot, x.StartTime, x.Deadline, x.Status,
                x.QuizDurationMinutesSnapshot, x.NavigationVersion,
                LastAnsweredAt = x.Answers.Max(n => (DateTime?)n.AnsweredAt),
                Total = x.Questions.Count,
                Answered = x.Answers.Count(n => n.SelectedOptionId != null),
                Question = x.Questions.OrderBy(q => q.OrderIndex).Select(q => new
                {
                    q.QuestionId, q.Text,
                    Options = q.Options.OrderBy(o => o.OrderIndex)
                        .Select(o => new FirstQuestionOptionDto(o.OptionId, o.Text)).ToList(),
                    Selected = x.Answers.Where(n => n.QuestionId == q.QuestionId)
                        .Select(n => n.SelectedOptionId).FirstOrDefault()
                }).FirstOrDefault()
            })
            .FirstOrDefaultAsync(ct);

        // Another student's attempt looks the same as a missing one.
        if (a is null || a.Question is null)
            return RequestResponse<FirstQuestionDto>.Fail(404);

        var now = DateTime.UtcNow;
        if (a.Status != AttemptStatus.InProgress || a.Deadline <= now)
            return RequestResponse<FirstQuestionDto>.Fail(409);

        // Saved-answer revision: time of the latest save in Unix milliseconds, 0 when nothing is saved.
        var answersVersion = a.LastAnsweredAt is DateTime last
            ? new DateTimeOffset(DateTime.SpecifyKind(last, DateTimeKind.Utc)).ToUnixTimeMilliseconds()
            : 0L;

        // SQL Server returns DateTime without a kind; mark it UTC so clients do not read it as local time.
        return RequestResponse<FirstQuestionDto>.Ok(new(
            r.AttemptId, a.QuizId, a.QuizTitleSnapshot,
            DateTime.SpecifyKind(a.StartTime, DateTimeKind.Utc), DateTime.SpecifyKind(a.Deadline, DateTimeKind.Utc),
            a.QuizDurationMinutesSnapshot ?? 0, now, a.Total, a.Answered,
            a.Question.QuestionId, a.Question.Text, a.Question.Options, a.Question.Selected,
            false, a.Total > 1, a.NavigationVersion, answersVersion), 200);
    }
}
