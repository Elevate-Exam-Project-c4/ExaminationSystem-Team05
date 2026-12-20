using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;
using System.Data;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Commands
{
    public record DeleteQuizCommand(Guid id) : IRequest<RequestResponse<bool>>, ITransactionalRequest
    {
        public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
    }

}
