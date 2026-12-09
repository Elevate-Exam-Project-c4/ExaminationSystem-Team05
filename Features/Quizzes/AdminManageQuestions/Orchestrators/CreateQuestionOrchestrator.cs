using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators
{
    public record CreateQuestionOrchestrator(string Text, string? Explanation)
        : IRequest<RequestResponse<Guid>>, ITransactionalRequest;
}
