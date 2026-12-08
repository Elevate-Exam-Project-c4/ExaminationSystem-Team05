using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;
using System.Data;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators
{
    public record UpdateQuestionOrchestrator(Guid QuestionId, string Text, string? Explanation)
       : IRequest<RequestResponse>, ITransactionalRequest
    {
        public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
    }
}
