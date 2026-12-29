using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class StartQuizAttemptOrchestratorHandler(
    IMediator mediator, IUnitOfWork unitOfWork, ILogger<StartQuizAttemptOrchestratorHandler> logger)
    : IRequestHandler<StartQuizAttemptOrchestrator, RequestResponse<StartAttemptOutcomeDto>>
{
    public async Task<RequestResponse<StartAttemptOutcomeDto>> Handle(
        StartQuizAttemptOrchestrator request, CancellationToken cancellationToken)
    {
        var overdue = await mediator.Send(new GetOverAttemptsQuery(request.StudentId), cancellationToken);

        if (!overdue.Success)
            return RequestResponse<StartAttemptOutcomeDto>.Fail(overdue.StatusCode, overdue.Errors);

        if (overdue.Data is null)
            return RequestResponse<StartAttemptOutcomeDto>.Fail(500);

        var finalized = new HashSet<Guid>();
        foreach (var id in overdue.Data)
        {
            var expiry = await Finalize(id, cancellationToken);
            if (!expiry.Success)
                return RequestResponse<StartAttemptOutcomeDto>.Fail(expiry.StatusCode, expiry.Errors);

            finalized.Add(id);
        }

        var concurrencyRetries = 0;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RequestResponse<StartAttemptOutcomeDto> result;

            try
            {
                result = await mediator.Send(
                    new CreateQuizAttemptOrchestrator(request.QuizId, request.StudentId), cancellationToken);
            }
            catch (DbUpdateException ex) when (IsActiveAttemptUniqueViolation(ex))
            {
                // The filtered unique index is the final guard against simultaneous starts.
                unitOfWork.ClearChangeTracker();
                result = RequestResponse<StartAttemptOutcomeDto>.Fail(409, new Dictionary<string, string[]>
                {
                    ["Concurrency"] = ["Another start is being processed. Reload and retry."]
                });
            }

            if (result.Success)
            {
                if (result.Data is not { } outcome)
                    return RequestResponse<StartAttemptOutcomeDto>.Fail(500);

                if (outcome.Created)
                    await ScheduleDeadline(outcome);

                return result;
            }

            if (result.Data is { RequiresFinalization: true } expired)
            {
                // Avoid looping forever if a previously reconciled attempt is still active.
                if (!finalized.Add(expired.AttemptId))
                    return RequestResponse<StartAttemptOutcomeDto>.Fail(409, result.Errors);

                var expiry = await Finalize(expired.AttemptId, cancellationToken);
                if (!expiry.Success)
                    return RequestResponse<StartAttemptOutcomeDto>.Fail(expiry.StatusCode, expiry.Errors);

                continue;
            }

            // Re-run the entire eligibility transaction once after a concurrent-start conflict.
            if (result.StatusCode == 409 && result.Errors?.ContainsKey("Concurrency") == true
                && concurrencyRetries++ == 0)
                continue;

            return result;
        }
    }

    private async Task<RequestResponse> Finalize(Guid attemptId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FinalizeExpiredAttemptOrchestrator(attemptId), cancellationToken);

        // A concurrently removed attempt cannot block creation.
        return result.StatusCode == 404 ? RequestResponse.Ok() : result;
    }

    private async Task ScheduleDeadline(StartAttemptOutcomeDto outcome)
    {
        // Creation is already committed. Browser cancellation must not suppress scheduling.
        try
        {
            var scheduled = await mediator.Send(new ScheduleAttemptDeadlineCommand(
                outcome.AttemptId, outcome.Deadline), CancellationToken.None);

            if (!scheduled.Success)
                logger.LogError("Could not schedule deadline for attempt {AttemptId}. Recovery will finalize it.",
                    outcome.AttemptId);
        }
        catch (Exception ex)
        {
            // The recurring recovery job is the fallback if scheduling cannot be completed.
            logger.LogError(ex, "Could not schedule deadline for attempt {AttemptId}. Recovery will finalize it.",
                outcome.AttemptId);
        }
    }

    private static bool IsActiveAttemptUniqueViolation(DbUpdateException exception)
        => exception.InnerException is SqlException sql
            && sql.Errors.Cast<SqlError>().Any(error => error.Number is 2601 or 2627
                && error.Message.Contains("IX_QuizAttempts_StudentId", StringComparison.Ordinal));
}
