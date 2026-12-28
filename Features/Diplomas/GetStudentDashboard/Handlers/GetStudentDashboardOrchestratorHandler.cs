using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Diplomas.GetStudentDashboard.Orchestrators;
using exam_system.Features.Diplomas.GetStudentDashboard.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Handlers;

public sealed class GetStudentDashboardOrchestratorHandler(IMediator mediator)
    : IRequestHandler<GetStudentDashboardOrchestrator, RequestResponse<StudentDashboardDto>>
{
    public async Task<RequestResponse<StudentDashboardDto>> Handle(
        GetStudentDashboardOrchestrator request, CancellationToken cancellationToken)
    {
        var overdue = await mediator.Send(new GetOverAttemptsQuery(request.StudentId), cancellationToken);
        if (!overdue.Success)
            return RequestResponse<StudentDashboardDto>.Fail(overdue.StatusCode, overdue.Errors);
        if (overdue.Data is null)
            return MissingData();

        // Each finalization commits in the existing timeout workflow before dashboard reads begin.
        foreach (var attemptId in overdue.Data)
        {
            var finalized = await mediator.Send(
                new FinalizeExpiredAttemptOrchestrator(attemptId), cancellationToken);
            if (!finalized.Success)
                return RequestResponse<StudentDashboardDto>.Fail(finalized.StatusCode, finalized.Errors);
            if (finalized.Data is null)
                return MissingData();
        }

        var diplomas = await mediator.Send(new GetStudentDiplomaProgressQuery(request.StudentId), cancellationToken);
        if (!diplomas.Success)
            return RequestResponse<StudentDashboardDto>.Fail(diplomas.StatusCode, diplomas.Errors);

        var activity = await mediator.Send(new GetStudentAttemptActivityQuery(request.StudentId), cancellationToken);
        if (!activity.Success)
            return RequestResponse<StudentDashboardDto>.Fail(activity.StatusCode, activity.Errors);

        if (diplomas.Data is null || activity.Data is null)
            return MissingData();

        return RequestResponse<StudentDashboardDto>.Ok(
            new(diplomas.Data, activity.Data.Metrics, activity.Data.RecentAttempts));
    }

    private static RequestResponse<StudentDashboardDto> MissingData()
        => RequestResponse<StudentDashboardDto>.Fail(500, new Dictionary<string, string[]>
        {
            ["Dashboard"] = ["Student dashboard data could not be loaded."]
        });
}
