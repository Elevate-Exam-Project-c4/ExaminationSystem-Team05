using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Queries;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Controllers
{
    [Authorize(Policy = "OnlyAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentPerformanceAnalyticsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentPerformanceAnalyticsController(IMediator mediator)
        {
            _mediator = mediator;
        }

       
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<StudentPerformanceAnalyticsViewModel>>>
        GetStudentPerformanceAnalytics(
            [FromQuery] DateTimeOffset? startDateUtc,
            [FromQuery] DateTimeOffset? endDateUtc,
            [FromQuery] Guid? diplomaId,
            CancellationToken cancellationToken = default)
        {
            // 1. Normalize timestamps to UTC and send Query to Handler
            var query = new GetStudentPerformanceAnalyticsQuery(
                startDateUtc?.UtcDateTime,
                endDateUtc?.UtcDateTime,
                diplomaId
            );

            var response = await _mediator.Send(query, cancellationToken);

            // 2. Handle Failure
            if (!response.Success)
            {
                return StatusCode(
                    response.StatusCode,
                    EndpointResponse<StudentPerformanceAnalyticsViewModel>
                        .Fail(response.StatusCode, "Failed to retrieve student performance analytics.",response.Errors)
                );
            }

            // 3. Map DTOs to ViewModels
            var viewModel = new StudentPerformanceAnalyticsViewModel
            {
                AverageScoresByDiploma = response.Data!.AverageScoresByDiploma
                    .Select(x => new DiplomaAverageScoreViewModel
                    {
                        DiplomaId = x.DiplomaId,
                        DiplomaName = x.DiplomaName,
                        AverageScore = x.AverageScore,
                        FinalizedAttemptsCount = x.FinalizedAttemptsCount
                    })
                    .ToList(),

                DailyAttemptCounts = response.Data.DailyAttemptCounts
                    .Select(x => new DailyAttemptCountViewModel
                    {
                        Date = x.Date,
                        AttemptCount = x.AttemptCount
                    })
                    .ToList()
            };

            // 4. Return Success Response
            return Ok(
                EndpointResponse<StudentPerformanceAnalyticsViewModel>
                    .Ok(viewModel)
            );
        }
    }
}
