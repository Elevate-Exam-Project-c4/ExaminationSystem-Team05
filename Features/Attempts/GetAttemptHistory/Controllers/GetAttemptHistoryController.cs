using exam_system.Features.Attempts.GetAttemptHistory.Orchestrators;
using exam_system.Features.Attempts.GetAttemptHistory.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.GetAttemptHistory.Controllers
{
    [Authorize(Roles = "Student")]
    [Route("api/[controller]")]
    [ApiController]
    public class GetAttemptHistoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GetAttemptHistoryController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<AttemptHistoryViewModel>>>> GetMyAttemptHistory(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            // 1. Send request to Orchestrator.
            var orchestratorRequest = new GetMyAttemptHistoryOrchestrator(pageNumber, pageSize);
            var response = await _mediator.Send(orchestratorRequest, cancellationToken);
            // 2. Handle failure.
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, EndpointResponse<PaginatedResult<AttemptHistoryViewModel>>.Fail(
                response.StatusCode,
                response.StatusCode == StatusCodes.Status401Unauthorized
                    ? "You are not authorized to access this resource."
                    : response.StatusCode == StatusCodes.Status400BadRequest
                        ? "Invalid pagination parameters."
                        : "Failed to retrieve attempt history.", response.Errors));
            }
            // 3. Map DTOs to ViewModels.
            var items = response.Data!.Items.Select(a => new AttemptHistoryViewModel
            {
                AttemptId = a.AttemptId,
                QuizId = a.QuizId,
                QuizTitle = a.QuizTitle,
                DiplomaId = a.DiplomaId,
                DiplomaTitle = a.DiplomaTitle,
                SubmittedAt = a.SubmittedAt,
                Score = a.Score,
                Status = a.Status,
                Passed = a.Passed,
                BestScore = a.BestScore,
                CanReview = a.CanReview,
                CanResume = a.CanResume,
                ReviewReleaseAt = a.ReviewReleaseAt
            }).ToList();

            // 4. Create paginated ViewModel result.
            var responseData = PaginatedResult<AttemptHistoryViewModel>.Create(
                items,
                response.Data.TotalCount,
                response.Data.PageNumber,
                response.Data.PageSize
            );

            // 5. Return successful response.
            return Ok(
                EndpointResponse<PaginatedResult<AttemptHistoryViewModel>>.Ok(
                    responseData,
                    StatusCodes.Status200OK,
                    "Attempt history retrieved successfully."
                )
            );
        }
    }
}
