using exam_system.Common.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizOrchestratorHandler(IMediator mediator)
    : IRequestHandler<UnpublishQuizOrchestrator, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        UnpublishQuizOrchestrator request, CancellationToken cancellationToken)
    {
        var state = await mediator.Send(new GetQuizUnpublishStateQuery(request.QuizId), cancellationToken);

        if (!state.Success)
            return RequestResponse<Guid>.Fail(state.StatusCode, state.Errors);

        if (state.Data is null)
            return RequestResponse<Guid>.Fail(500);

        if (state.Data.Status == QuizStatus.Draft)
            return RequestResponse<Guid>.Ok(request.QuizId);

        var expiredIds = state.Data.ExpiredAttemptIds;
        var processedIds = new HashSet<Guid>();

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            foreach (var attemptId in expiredIds)
            {
                // Do not loop if a previously processed attempt is still unfinished.
                if (!processedIds.Add(attemptId))
                    return RequestResponse<Guid>.Fail(409, new Dictionary<string, string[]>
                    {
                        [nameof(request.QuizId)] = ["An expired attempt remains unfinished. Retry unpublishing."]
                    });

                var finalized = await mediator.Send(
                    new FinalizeExpiredAttemptOrchestrator(attemptId), cancellationToken);

                // A concurrently deleted attempt no longer blocks the final guard.
                if (!finalized.Success && finalized.StatusCode != 404)
                    return RequestResponse<Guid>.Fail(finalized.StatusCode, finalized.Errors);
            }

            var result = await mediator.Send(new UnpublishQuizCommand(request.QuizId), cancellationToken);

            if (result.Success)
                return RequestResponse<Guid>.Ok(request.QuizId);

            // An attempt may have crossed its deadline during the preceding work.
            if (result.StatusCode != 409 || result.Data is not { ExpiredAttemptIds.Count: > 0 })
                return RequestResponse<Guid>.Fail(result.StatusCode, result.Errors);

            expiredIds = result.Data.ExpiredAttemptIds;
        }
    }
}
