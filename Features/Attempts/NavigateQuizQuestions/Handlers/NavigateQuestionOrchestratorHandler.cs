using exam_system.Common.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.NavigateQuizQuestions.Commands;
using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Attempts.NavigateQuizQuestions.Orchestrators;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Handlers;

public sealed class NavigateQuestionOrchestratorHandler(IMediator mediator)
    : IRequestHandler<NavigateQuestionOrchestrator, RequestResponse<CurrentAttemptQuestionDto>>
{
    public async Task<RequestResponse<CurrentAttemptQuestionDto>> Handle(
        NavigateQuestionOrchestrator request, CancellationToken cancellationToken)
    {
        var moved = await mediator.Send(new NavigateQuestionCommand(
            request.AttemptId, request.StudentId, request.CurrentQuestionId,
            request.ExpectedNavigationVersion, request.Action, request.TargetQuestionNumber),
            cancellationToken);

        if (!moved.Success)
        {
            if (moved.StatusCode == 409 &&
                moved.Errors?.ContainsKey(NavigateQuestionCommand.ExpiredAttemptConflict) == true)
                return await HandleExpiry(request, moved, cancellationToken);

            return RequestResponse<CurrentAttemptQuestionDto>.Fail(moved.StatusCode, moved.Errors);
        }

        // The transaction has committed. A failed read cannot undo the position or a saved answer.
        var current = await mediator.Send(new GetCurrentAttemptQuestionQuery(
            request.AttemptId, request.StudentId), cancellationToken);

        if (!current.Success)
        {
            if (current.StatusCode == 409)
                return await HandleExpiry(request, current, cancellationToken);

            return Reload(current.StatusCode, current.Errors);
        }

        if (current.Data is not { } question)
            return Reload(500);

        var nextVersion = (long)request.ExpectedNavigationVersion + 1;
        var matchesAcceptedMove = request.Action == NavigationAction.Revisit
            ? question.QuestionNumber == request.TargetQuestionNumber &&
              (question.NavigationVersion == request.ExpectedNavigationVersion ||
               question.NavigationVersion == nextVersion)
            : question.NavigationVersion == nextVersion;

        if (!matchesAcceptedMove)
            return Reload(409);

        return current;
    }

    private async Task<RequestResponse<CurrentAttemptQuestionDto>> HandleExpiry(
        NavigateQuestionOrchestrator request, RequestResponse failure, CancellationToken cancellationToken)
    {
        // Verify ownership again before invoking the shared timeout write.
        var state = await mediator.Send(new GetResumeAttemptStateQuery(
            request.AttemptId, request.StudentId), cancellationToken);

        if (!state.Success)
            return RequestResponse<CurrentAttemptQuestionDto>.Fail(state.StatusCode, state.Errors);

        if (state.Data is not { } attempt)
            return Reload(500);

        if (attempt.Status == AttemptStatus.InProgress && attempt.Deadline <= DateTime.UtcNow)
        {
            var finalized = await mediator.Send(
                new FinalizeExpiredAttemptOrchestrator(request.AttemptId), cancellationToken);

            if (!finalized.Success)
                return Reload(finalized.StatusCode, finalized.Errors);
        }

        return Reload(failure.StatusCode, failure.Errors);
    }

    private static RequestResponse<CurrentAttemptQuestionDto> Reload(
        int status, IDictionary<string, string[]>? errors = null)
    {
        var responseErrors = errors is null
            ? new Dictionary<string, string[]>()
            : new Dictionary<string, string[]>(errors);

        responseErrors["Resume"] = ["Reload the saved attempt position through Resume before navigating again."];
        return RequestResponse<CurrentAttemptQuestionDto>.Fail(status, responseErrors);
    }
}
