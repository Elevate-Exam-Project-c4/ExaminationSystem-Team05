using exam_system.Features.Attempts.AnswerQuestion.Commands;
using exam_system.Features.Attempts.AnswerQuestion.Orchestrators;
using exam_system.Features.Attempts.AnswerQuestion.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Handlers
{
    public class SaveAnswerOrchestratorHandler(IMediator mediator)
       : IRequestHandler<SaveAnswerOrchestrator, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            SaveAnswerOrchestrator request, CancellationToken cancellationToken)
        {
            var check = await mediator.Send(
                new ValidateAnswerSaveQuery(
                    request.AttemptId,
                    request.StudentId,
                    request.QuestionId,
                    request.SelectedOptionId,
                    request.ExpectedNavigationVersion),
                cancellationToken);

            if (!check.Success)
                return RequestResponse.Fail(check.StatusCode, check.Errors);

            return await mediator.Send(
                new SaveAnswerCommand(
                    request.AttemptId,
                    request.QuestionId,
                    request.SelectedOptionId,
                    request.ExpectedAnsweredAt),
                cancellationToken);
        }
    }
}
