using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers;

public sealed class CheckQuizMembershipEditableQueryHandler(IGenericRepository<Quiz> repo)
    : IRequestHandler<CheckQuizMembershipEditableQuery, RequestResponse>
{
    public async Task<RequestResponse> Handle(CheckQuizMembershipEditableQuery request, CancellationToken cancellationToken)
    {
        var quiz = await repo.GetAll().AsNoTracking()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted)
            .Select(q => new { q.Status, HasAttempts = q.Attempts.Any() })
            .FirstOrDefaultAsync(cancellationToken);
        if (quiz is null)
            return RequestResponse.Fail(404, new Dictionary<string, string[]>
            {
                ["QuizId"] = [$"Quiz with ID {request.QuizId} not found."]
            });
        if (quiz.Status != QuizStatus.Draft || quiz.HasAttempts)
            return RequestResponse.Fail(409, new Dictionary<string, string[]>
            {
                ["QuizId"] = ["Only a draft quiz with no previous attempts can be configured."]
            });
        return RequestResponse.Ok();
    }
}

public sealed class ValidateQuizMembershipQuestionIdsQueryHandler(IGenericRepository<Question> repo)
    : IRequestHandler<ValidateQuizMembershipQuestionIdsQuery, RequestResponse>
{
    public async Task<RequestResponse> Handle(ValidateQuizMembershipQuestionIdsQuery request, CancellationToken cancellationToken)
    {
        var existingQuestionIds = await repo.GetAll().AsNoTracking()
            .Where(q => request.QuestionIds.Contains(q.Id) && !q.IsDeleted)
            .Select(q => q.Id)
            .ToListAsync(cancellationToken);
        var invalidIds = request.QuestionIds.Except(existingQuestionIds).ToList();
        if (invalidIds.Count > 0)
            return RequestResponse.Fail(400, new Dictionary<string, string[]>
            {
                ["Questions"] = [$"Questions not found or deleted: {string.Join(", ", invalidIds)}"]
            });
        return RequestResponse.Ok();
    }
}
