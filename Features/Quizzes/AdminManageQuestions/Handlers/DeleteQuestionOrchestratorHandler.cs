using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class DeleteQuestionOrchestratorHandler(IMediator mediator)
        : IRequestHandler<DeleteQuestionOrchestrator, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            DeleteQuestionOrchestrator request, CancellationToken cancellationToken)
        {
            var check = await mediator.Send(
                new ValidateQuestionModifiableQuery(request.QuestionId, "deleted"), cancellationToken);

            if (!check.Success)
            {
                return RequestResponse.Fail(check.StatusCode, check.Errors);
            }

            var detachedFromQuizzes = await mediator.Send(
                new DetachQuestionFromQuizzes { QuestionId = request.QuestionId },
                cancellationToken);

            if (!detachedFromQuizzes.Success)
            {
                return RequestResponse.Fail(detachedFromQuizzes.StatusCode, detachedFromQuizzes.Errors);
            }

            var detachedOptions = await mediator.Send(
                new DetachQuestionOptions { QuestionId = request.QuestionId },
                cancellationToken);

            if (!detachedOptions.Success)
            {
                return RequestResponse.Fail(detachedOptions.StatusCode, detachedOptions.Errors);
            }

            return await mediator.Send(
                new DeleteQuestion { QuestionId = request.QuestionId },
                cancellationToken);
        }
    }
}
