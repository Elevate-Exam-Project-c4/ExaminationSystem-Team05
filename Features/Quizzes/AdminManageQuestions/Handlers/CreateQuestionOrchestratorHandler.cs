using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class CreateQuestionOrchestratorHandler(IMediator mediator)
          : IRequestHandler<CreateQuestionOrchestrator, RequestResponse<Guid>>
    {
        public async Task<RequestResponse<Guid>> Handle(
            CreateQuestionOrchestrator request, CancellationToken cancellationToken)
        {
            return await mediator.Send(
                new CreateQuestion { Text = request.Text, Explanation = request.Explanation },
                cancellationToken);
        }
    }
}
