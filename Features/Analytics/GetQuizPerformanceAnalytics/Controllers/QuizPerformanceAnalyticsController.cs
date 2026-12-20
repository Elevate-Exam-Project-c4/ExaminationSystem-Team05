using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Controllers;

[Route("api/admin/analytics/quiz-performance")]
[ApiController]
[Authorize(Roles = "Admin")]
public class QuizPerformanceAnalyticsController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Retrieves quiz performance and weak question analytics for administrators.
    /// </summary>
    /// <param name="startDateUtc">
    /// Inclusive start timestamp in offset-aware ISO 8601 format with an explicit UTC indicator or timezone offset
    /// (for example, <c>2026-12-05T08:00:00Z</c> or <c>2026-12-05T10:00:00+02:00</c>).
    /// </param>
    /// <param name="endDateUtc">
    /// Exclusive end timestamp in offset-aware ISO 8601 format with an explicit UTC indicator or timezone offset
    /// (for example, <c>2026-12-05T08:00:00Z</c> or <c>2026-12-05T10:00:00+02:00</c>).
    /// </param>
    /// <param name="diplomaId">Optional diploma identifier filter.</param>
    /// <param name="cancellationToken">HTTP request cancellation token.</param>
    [HttpGet]
    public async Task<ActionResult<EndpointResponse<QuizPerformanceAnalyticsViewModel>>> GetQuizPerformanceAnalytics(
        [FromQuery] DateTimeOffset? startDateUtc,
        [FromQuery] DateTimeOffset? endDateUtc,
        [FromQuery] Guid? diplomaId,
        CancellationToken cancellationToken = default)
    {
        var query = new GetQuizPerformanceAnalyticsQuery(
            startDateUtc?.UtcDateTime,
            endDateUtc?.UtcDateTime,
            diplomaId);

        var response = await _mediator.Send(query, cancellationToken);

        if (!response.Success)
        {
            return StatusCode(
                response.StatusCode,
                EndpointResponse<QuizPerformanceAnalyticsViewModel>.Fail(
                    response.StatusCode,
                    response.StatusCode == StatusCodes.Status400BadRequest
                        ? "Invalid filter parameters."
                        : "Failed to retrieve quiz performance analytics.",
                    response.Errors));
        }

        var data = response.Data!;
        var viewModel = new QuizPerformanceAnalyticsViewModel
        {
            QuizPerformance = data.QuizPerformance
                .Select(x => new QuizPerformanceItemViewModel
                {
                    QuizId = x.QuizId,
                    QuizTitle = x.QuizTitle,
                    TotalAttempts = x.TotalAttempts,
                    PassedAttempts = x.PassedAttempts,
                    FailedAttempts = x.FailedAttempts,
                    PassRate = x.PassRate
                })
                .ToList(),
            WeakQuestions = data.WeakQuestions
                .Select(x => new WeakQuestionViewModel
                {
                    QuestionId = x.QuestionId,
                    QuestionText = x.QuestionText,
                    TotalAppearances = x.TotalAppearances,
                    CorrectResponses = x.CorrectResponses,
                    IncorrectResponses = x.IncorrectResponses,
                    CorrectRate = x.CorrectRate
                })
                .ToList()
        };

        return Ok(EndpointResponse<QuizPerformanceAnalyticsViewModel>.Ok(
            viewModel,
            StatusCodes.Status200OK,
            "Quiz performance analytics retrieved successfully."));
    }
}
