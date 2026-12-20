using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class UpdateQuestionOrchestratorHandler(IMediator mediator)
        : IRequestHandler<UpdateQuestionOrchestrator, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            UpdateQuestionOrchestrator request, CancellationToken cancellationToken)
        {
            var check = await mediator.Send(
                new ValidateQuestionModifiableQuery(request.QuestionId, "modified"), cancellationToken);

            if (!check.Success)
            {
                return RequestResponse.Fail(check.StatusCode, check.Errors);
            }

            return await mediator.Send(
                new UpdateQuestion
                {
                    QuestionId = request.QuestionId,
                    Text = request.Text,
                    Explanation = request.Explanation
                },
                cancellationToken);
        }
    }
}
