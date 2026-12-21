using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

internal sealed class GetQuizStartDataQueryHandler(IGenericRepository<Quiz> quizRepo)
    : IRequestHandler<GetQuizStartDataQuery, RequestResponse<QuizStartDataDto>>
{
    public async Task<RequestResponse<QuizStartDataDto>> Handle(
        GetQuizStartDataQuery request, CancellationToken cancellationToken)
    {
        var quiz = await quizRepo.GetAll()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .Select(q => new QuizStartDataDto(
                q.Id, q.Title, q.Status, q.StartDate, q.EndDate, q.DurationMinutes,
                q.PassScore, q.MaxAttempts,
                q.Diploma.Enrollments.Any(e => e.StudentId == request.StudentId && !e.IsDeleted),
                q.Attempts.Count(a => a.StudentId == request.StudentId && !a.IsDeleted
                    && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut)),
                q.QuizQuestions.Where(link => !link.IsDeleted)
                    .OrderBy(link => link.OrderIndex)
                    .Select(link => new QuizStartQuestionDto(
                        link.QuestionId, link.Question.Text, link.Question.Explanation,
                        link.Question.QuestionOptions.Where(choice => !choice.IsDeleted)
                            .OrderBy(choice => choice.OrderIndex)
                            .Select(choice => new QuizStartOptionDto(
                                choice.OptionId, choice.Option.Text, choice.IsCorrect)).ToList())).ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        return quiz is null
            ? RequestResponse<QuizStartDataDto>.Fail(404, new Dictionary<string, string[]>
            {
                [nameof(request.QuizId)] = ["Quiz or diploma not found."]
            })
            : RequestResponse<QuizStartDataDto>.Ok(quiz);
    }
}
