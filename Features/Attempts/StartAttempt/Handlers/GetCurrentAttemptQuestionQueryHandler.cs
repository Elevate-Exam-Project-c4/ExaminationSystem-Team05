using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class GetCurrentAttemptQuestionQueryHandler(IGenericRepository<QuizAttempt> attemptRepo)
    : IRequestHandler<GetCurrentAttemptQuestionQuery, RequestResponse<CurrentAttemptQuestionDto>>
{
    public async Task<RequestResponse<CurrentAttemptQuestionDto>> Handle(
        GetCurrentAttemptQuestionQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var attempt = await attemptRepo.GetAll()
            .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
            .Select(a => new
            {
                a.Id,
                a.StudentId,
                a.QuizId,
                a.QuizTitleSnapshot,
                a.Status,
                a.StartTime,
                a.Deadline,
                a.QuizDurationMinutesSnapshot,
                a.NavigationVersion,
                a.CurrentQuestionIndex,
                TotalQuestions = a.Questions.Count,
                AnsweredCount = a.Answers.Count(answer => answer.SelectedOptionId != null),
                Question = a.Questions.Where(q => q.OrderIndex == a.CurrentQuestionIndex
                    && a.StudentId == request.StudentId && a.Status == AttemptStatus.InProgress
                    && a.Deadline > now)
                    .Select(q => new
                    {
                        q.QuestionId,
                        q.OrderIndex,
                        q.Text,
                        Options = q.Options.OrderBy(o => o.OrderIndex)
                            .Select(o => new CurrentAttemptOptionDto(o.OptionId, o.Text)).ToList(),
                        SelectedOptionId = a.Answers.Where(answer => answer.QuestionId == q.QuestionId)
                            .Select(answer => answer.SelectedOptionId).FirstOrDefault(),
                        AnsweredAt = a.Answers.Where(answer => answer.QuestionId == q.QuestionId)
                            .Select(answer => (DateTime?)answer.AnsweredAt).FirstOrDefault()
                    }).FirstOrDefault()
            }).SingleOrDefaultAsync(cancellationToken);

        if (attempt is null)
            return Fail(404, "Attempt not found.");

        if (attempt.StudentId != request.StudentId)
            return Fail(403, "Attempt does not belong to this student.");

        var serverTime = DateTime.UtcNow;
        if (attempt.Status != AttemptStatus.InProgress || attempt.Deadline <= serverTime)
            return Fail(409, "Attempt is no longer available for answering.");

        if (attempt.Question is not { } question || attempt.QuizDurationMinutesSnapshot is not { } duration)
            return Fail(500, "The attempt is missing its saved question or original duration.");

        var dto = new CurrentAttemptQuestionDto(
            attempt.Id, attempt.QuizId, attempt.QuizTitleSnapshot,
            DateTime.SpecifyKind(attempt.StartTime, DateTimeKind.Utc),
            DateTime.SpecifyKind(attempt.Deadline, DateTimeKind.Utc),
            duration, serverTime, attempt.TotalQuestions, attempt.AnsweredCount,
            attempt.NavigationVersion, question.QuestionId, question.OrderIndex + 1,
            question.Text, question.Options, question.SelectedOptionId,
            question.AnsweredAt is { } revision ? DateTime.SpecifyKind(revision, DateTimeKind.Utc) : null,
            attempt.CurrentQuestionIndex > 0, attempt.CurrentQuestionIndex < attempt.TotalQuestions - 1);

        return RequestResponse<CurrentAttemptQuestionDto>.Ok(dto);
    }

    private static RequestResponse<CurrentAttemptQuestionDto> Fail(int statusCode, string message)
        => RequestResponse<CurrentAttemptQuestionDto>.Fail(statusCode, new Dictionary<string, string[]>
        {
            ["AttemptId"] = [message]
        });
}
