using exam_system.Features.Attempts.SubmitAttempt.Commands;
using exam_system.Features.Attempts.SubmitAttempt.Orchestrators;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Attempts.SubmitAttempt.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.SubmitAttempt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "OnlyStudent")]
    public sealed class SubmitAttemptController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SubmitAttemptController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{attemptId:guid}")]
        public async Task<IActionResult> SubmitAttempt(
            Guid attemptId,
            CancellationToken cancellationToken)
        {
            if (!User.TryGetUserId(out var studentId))
                return Unauthorized(EndpointResponse.Fail(401, "Invalid student identity."));

            var submitResult = await _mediator.Send(
                new SubmitAttemptOrchestrator(attemptId, studentId),
                cancellationToken);

            if (!submitResult.Success)
                return StatusCode(
                    submitResult.StatusCode,
                    EndpointResponse.Fail(submitResult.StatusCode, "Failed to submit the attempt.", submitResult.Errors));

            var summaryResult = await _mediator.Send(
                new GetAttemptSubmissionSummaryQuery(attemptId, studentId),
                cancellationToken);

            if (!summaryResult.Success || summaryResult.Data is null)
                return StatusCode(
                    summaryResult.StatusCode,
                    EndpointResponse.Fail(summaryResult.StatusCode, "Failed to retrieve the submission summary.", summaryResult.Errors));

            var dto = summaryResult.Data;
            var viewModel = new AttemptSubmissionSummaryViewModel(
                AttemptId: dto.AttemptId,
                Status: dto.Status,
                Score: dto.Score,
                Passed: dto.Passed,
                PassScoreSnapshot: dto.PassScoreSnapshot,
                TotalQuestions: dto.TotalQuestions,
                AnsweredQuestions: dto.AnsweredQuestions,
                UnansweredQuestions: dto.UnansweredQuestions,
                SubmittedAt: dto.SubmittedAt,
                BestScore: dto.BestScore,
                ReviewReleaseAt: dto.ReviewReleaseAt,
                IsReviewAvailable: dto.IsReviewAvailable);

            return Ok(EndpointResponse<AttemptSubmissionSummaryViewModel>.Ok(viewModel));
        }
    }
}
