using exam_system.Common.Behaviors;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators
{
    public record ReplaceQuestionOptionsOrchestrator(Guid QuestionId,IReadOnlyList<QuestionOptionInput> Options) : IRequest<RequestResponse<Guid>>, ITransactionalRequest;

}
