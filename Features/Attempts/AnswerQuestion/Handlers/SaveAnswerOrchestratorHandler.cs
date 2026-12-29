using exam_system.Features.Attempts.AnswerQuestion.Orchestrators;
using exam_system.Features.Attempts.AnswerQuestion.Queries;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Handlers;

public class SaveAnswerOrchestratorHandler(IMediator mediator)
    : IRequestHandler<SaveAnswerOrchestrator, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        SaveAnswerOrchestrator request, CancellationToken cancellationToken)
    {
        var save = await mediator.Send(new SaveAnswerTransactionOrchestrator(request), cancellationToken);

        if (save.Success || save.StatusCode != 409 ||
            save.Errors?.ContainsKey(ValidateAnswerSaveQuery.ExpiredAttemptErrorKey) != true)
            return save;

        // The ownership check already passed and the save transaction has ended.
        var finalized = await mediator.Send(
            new FinalizeExpiredAttemptOrchestrator(request.AttemptId), cancellationToken);

        return finalized.Success ? save : RequestResponse.Fail(finalized.StatusCode, finalized.Errors);
    }
}
