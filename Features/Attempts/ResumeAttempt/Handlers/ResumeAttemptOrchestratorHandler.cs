using exam_system.Common.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Handlers;

public sealed class ResumeAttemptOrchestratorHandler(IMediator mediator)
    : IRequestHandler<ResumeAttemptOrchestrator, RequestResponse<ResumeAttemptDto>>
{
    public async Task<RequestResponse<ResumeAttemptDto>> Handle(
        ResumeAttemptOrchestrator request, CancellationToken cancellationToken)
    {
        var current = await mediator.Send(new GetCurrentAttemptQuestionQuery(
            request.AttemptId, request.StudentId), cancellationToken);

        if (current.Success)
        {
            if (current.Data is null)
                return RequestResponse<ResumeAttemptDto>.Fail(500);

            return RequestResponse<ResumeAttemptDto>.Ok(
                new(request.AttemptId, false, current.Data, null));
        }

        // Missing, foreign-owned and unexpected read failures cannot trigger finalization.
        if (current.StatusCode != 409)
            return RequestResponse<ResumeAttemptDto>.Fail(current.StatusCode, current.Errors);

        var state = await mediator.Send(new GetResumeAttemptStateQuery(
            request.AttemptId, request.StudentId), cancellationToken);

        if (!state.Success)
            return RequestResponse<ResumeAttemptDto>.Fail(state.StatusCode, state.Errors);

        if (state.Data is not { } attempt)
            return RequestResponse<ResumeAttemptDto>.Fail(500);

        if (attempt.Status == AttemptStatus.InProgress)
        {
            if (attempt.Deadline > DateTime.UtcNow)
                return RequestResponse<ResumeAttemptDto>.Fail(current.StatusCode, current.Errors);

            // EXAM-21 owns the write transaction; the current-question read remains read-only.
            var expiry = await mediator.Send(
                new FinalizeExpiredAttemptOrchestrator(request.AttemptId), cancellationToken);

            if (!expiry.Success)
                return RequestResponse<ResumeAttemptDto>.Fail(expiry.StatusCode, expiry.Errors);

            if (expiry.Data is null)
                return RequestResponse<ResumeAttemptDto>.Fail(500);

            if (expiry.Data.State == AttemptExpiryState.NotDue)
                return RequestResponse<ResumeAttemptDto>.Fail(current.StatusCode, current.Errors);
        }

        // Re-read the committed finalized outcome, including when another request finalized it.
        var summary = await mediator.Send(new GetAttemptSubmissionSummaryQuery(
            request.AttemptId, request.StudentId), cancellationToken);

        if (!summary.Success)
            return RequestResponse<ResumeAttemptDto>.Fail(summary.StatusCode, summary.Errors);

        if (summary.Data is null)
            return RequestResponse<ResumeAttemptDto>.Fail(500);

        return RequestResponse<ResumeAttemptDto>.Ok(
            new(request.AttemptId, true, null, summary.Data));
    }
}
