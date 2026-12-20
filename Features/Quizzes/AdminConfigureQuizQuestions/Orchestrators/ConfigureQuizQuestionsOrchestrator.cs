using exam_system.Common.Behaviors;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO;
using exam_system.Features.Shared;
using MediatR;
using System.Data;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators
{
    public record ConfigureQuizQuestionsOrchestrator(
        Guid QuizId,
        IReadOnlyList<QuizQuestionItemDto> Questions)
        : IRequest<RequestResponse<Guid>>, ITransactionalRequest
    {
        public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
    }
}
