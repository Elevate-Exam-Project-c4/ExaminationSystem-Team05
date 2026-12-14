using exam_system.Features.Attempts.ReviewAttempt.Queries;
using exam_system.Features.Attempts.ReviewAttempt.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.ReviewAttempt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OnlyStudent")]
    public class ReviewAttemptController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;

        [HttpGet("{attemptId:guid}")]
        public async Task<ActionResult<EndpointResponse<ReviewAttemptViewModel>>> GetReviewAttempt(
            [FromRoute] Guid attemptId,
            CancellationToken cancellationToken)
        {
            if (!User.TryGetUserId(out var studentId))
                return Unauthorized(EndpointResponse.Fail(401, "Invalid student identity."));
            var result = await mediator.Send(new ReviewAttemptQuery(attemptId,studentId), cancellationToken);
            if(!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<ReviewAttemptViewModel>.Fail(result.StatusCode, "Failed to retrieve the review attempt.", result.Errors));
            };
            var Questions = result.Data!.Questions
                .Select(q => new ReviewQuestionStatusViewModel(
                    QuestionNumber: q.QuestionNumber,
                    IsAnswered: q.IsAnswered))
                .ToList();
            var answeredCount = result.Data!.AnsweredCount;
            var totalQuestions = result.Data!.TotalQuestions;

            var response = new ReviewAttemptViewModel(
                AttemptId: result.Data!.AttemptId,
                TotalQuestions: totalQuestions,
                AnsweredCount: answeredCount,
                UnansweredCount: totalQuestions - answeredCount,
                Questions: Questions
                );

            return StatusCode(result.StatusCode, EndpointResponse<ReviewAttemptViewModel>.Ok(response, result.StatusCode, "Success"));

        }



    }
}
