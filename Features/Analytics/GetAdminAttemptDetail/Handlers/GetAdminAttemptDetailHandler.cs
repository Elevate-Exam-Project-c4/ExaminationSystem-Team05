using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.GetAdminAttemptDetail.DTOs;
using exam_system.Features.Analytics.GetAdminAttemptDetail.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminAttemptDetail.Handlers;

public class GetAdminAttemptDetailHandler(IGenericRepository<QuizAttempt> repository)
    : IRequestHandler<GetAdminAttemptDetailQuery, RequestResponse<AdminAttemptDetailDto>>
{
    private readonly IGenericRepository<QuizAttempt> _repository = repository;

    public async Task<RequestResponse<AdminAttemptDetailDto>> Handle(
        GetAdminAttemptDetailQuery request,
        CancellationToken cancellationToken)
    {
        var attempt = await _repository.GetAll()
            .AsNoTracking()
            .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
            .Select(a => new
            {
                a.Id,
                a.StudentId,
                a.QuizId,
                a.QuizTitleSnapshot,
                a.PassScoreSnapshot,
                a.Status,
                a.StartTime,
                a.Deadline,
                a.SubmittedAt,
                a.Score,
                a.Passed,
                Questions = a.Questions
                    .OrderBy(q => q.OrderIndex)
                    .Select(q => new
                    {
                        q.QuestionId,
                        q.OrderIndex,
                        q.Text,
                        q.Explanation,
                        Options = q.Options
                            .OrderBy(o => o.OrderIndex)
                            .Select(o => new
                            {
                                o.OptionId,
                                o.OrderIndex,
                                o.Text,
                                o.IsCorrect
                            })
                            .ToList(),
                        Answer = a.Answers
                            .Where(ans => ans.QuestionId == q.QuestionId)
                            .Select(ans => new
                            {
                                ans.SelectedOptionId,
                                ans.IsCorrect,
                                ans.AnsweredAt
                            })
                            .FirstOrDefault()
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
        {
            return RequestResponse<AdminAttemptDetailDto>.Fail(
                StatusCodes.Status404NotFound,
                new Dictionary<string, string[]>
                {
                    { "Attempt", ["Attempt was not found."] }
                });
        }

        var isActive = attempt.Status == AttemptStatus.InProgress;

        var dto = new AdminAttemptDetailDto
        {
            AttemptId = attempt.Id,
            StudentId = attempt.StudentId,
            QuizId = attempt.QuizId,
            QuizTitle = attempt.QuizTitleSnapshot,
            PassScore = attempt.PassScoreSnapshot,
            Status = attempt.Status.ToString(),
            StartTime = attempt.StartTime,
            Deadline = attempt.Deadline,
            SubmittedAt = attempt.SubmittedAt,
            Score = isActive ? null : attempt.Score,
            Passed = isActive ? null : attempt.Passed,
            Questions = attempt.Questions
                .Select(q => new AdminAttemptQuestionDetailDto
                {
                    QuestionId = q.QuestionId,
                    OrderIndex = q.OrderIndex,
                    Text = q.Text,
                    SelectedOptionId = q.Answer?.SelectedOptionId,
                    AnsweredAt = q.Answer?.AnsweredAt,
                    CorrectOptionId = isActive
                        ? null
                        : q.Options.FirstOrDefault(o => o.IsCorrect)?.OptionId,
                    IsCorrect = isActive
                        ? null
                        : (q.Answer?.IsCorrect ?? false),
                    Explanation = isActive ? null : q.Explanation,
                    Options = q.Options
                        .Select(o => new AdminAttemptOptionDetailDto
                        {
                            OptionId = o.OptionId,
                            OrderIndex = o.OrderIndex,
                            Text = o.Text,
                            IsCorrect = isActive ? null : o.IsCorrect
                        })
                        .ToList()
                })
                .ToList()
        };

        return RequestResponse<AdminAttemptDetailDto>.Ok(dto);
    }
}
