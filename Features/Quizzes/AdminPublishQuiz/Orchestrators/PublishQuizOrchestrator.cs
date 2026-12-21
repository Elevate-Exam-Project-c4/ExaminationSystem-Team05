using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;

public sealed record PublishQuizOrchestrator(Guid QuizId)
    : IRequest<RequestResponse<QuizReadinessDto>>, ITransactionalRequest
{
    public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
}
