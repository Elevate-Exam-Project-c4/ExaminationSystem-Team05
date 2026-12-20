using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;
using System.Data;

namespace exam_system.Features.Attempts.AnswerQuestion.Orchestrators
{
    public record SaveAnswerOrchestrator(
         Guid AttemptId,
         Guid StudentId,
         Guid QuestionId,
         Guid? SelectedOptionId,
         int ExpectedNavigationVersion,
         DateTime? ExpectedAnsweredAt) : IRequest<RequestResponse>, ITransactionalRequest
    {
        public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
    }
}
