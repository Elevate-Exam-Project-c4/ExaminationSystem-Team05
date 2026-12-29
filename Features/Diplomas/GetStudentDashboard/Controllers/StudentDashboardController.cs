using exam_system.Features.Diplomas.GetStudentDashboard.Orchestrators;
using exam_system.Features.Diplomas.GetStudentDashboard.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Controllers;

[ApiController]
[Route("api/student/dashboard")]
[Authorize(Policy = "OnlyStudent")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class StudentDashboardController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<EndpointResponse<StudentDashboardViewModel>>> Get(
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var studentId))
            return Unauthorized(EndpointResponse.Fail(401, "Invalid student identity."));

        var result = await mediator.Send(new GetStudentDashboardOrchestrator(studentId), cancellationToken);

        if (!result.Success || result.Data is not { } dashboard)
        {
            var status = result.Success ? 500 : result.StatusCode;
            return StatusCode(status, EndpointResponse<StudentDashboardViewModel>.Fail(
                status, "Cannot load the student dashboard.", result.Errors));
        }

        var diplomas = dashboard.Diplomas.Select(d => new StudentDiplomaProgressViewModel(
            d.DiplomaId, d.Title, d.TotalQuizzes, d.AttemptedQuizzes, d.PassedQuizzes, d.IsCompleted,
            d.Quizzes.Select(q => new StudentQuizProgressViewModel(
                q.QuizId, q.Title, q.BestScore, q.IsAttempted, q.IsPassed)).ToList())).ToList();

        var metrics = new StudentAttemptMetricsViewModel(
            dashboard.Metrics.FinalizedAttempts, dashboard.Metrics.AverageScore,
            dashboard.Metrics.PassRate, dashboard.Metrics.TimeSpentSeconds);

        var recent = dashboard.RecentAttempts.Select(a => new StudentRecentAttemptViewModel(
            a.AttemptId, a.QuizId, a.QuizTitle, a.Status.ToString(),
            DateTime.SpecifyKind(a.StartedAt, DateTimeKind.Utc),
            a.SubmittedAt is { } submitted ? DateTime.SpecifyKind(submitted, DateTimeKind.Utc) : null,
            a.Score, a.Passed)).ToList();

        return Ok(EndpointResponse<StudentDashboardViewModel>.Ok(
            new(diplomas, metrics, recent)));
    }
}
