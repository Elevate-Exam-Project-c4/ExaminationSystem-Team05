using exam_system.Features.Attempts.AnswerQuestion.Commands;
using exam_system.Features.Attempts.AnswerQuestion.Orchestrators;
using exam_system.Features.Attempts.AnswerQuestion.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Handlers;

internal sealed class SaveAnswerTransactionOrchestratorHandler(IMediator mediator)
    : IRequestHandler<SaveAnswerTransactionOrchestrator, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        SaveAnswerTransactionOrchestrator transaction, CancellationToken cancellationToken)
    {
        var request = transaction.Request;
        var check = await mediator.Send(new ValidateAnswerSaveQuery(
            request.AttemptId, request.StudentId, request.QuestionId, request.SelectedOptionId,
            request.ExpectedNavigationVersion), cancellationToken);

        if (!check.Success)
            return RequestResponse.Fail(check.StatusCode, check.Errors);

        return await mediator.Send(new SaveAnswerCommand(
            request.AttemptId, request.QuestionId, request.SelectedOptionId, request.ExpectedAnsweredAt,
            check.Data), cancellationToken);
    }
}
