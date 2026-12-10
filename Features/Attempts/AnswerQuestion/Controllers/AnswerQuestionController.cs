using exam_system.Features.Attempts.AnswerQuestion.Orchestrators;
using exam_system.Features.Attempts.AnswerQuestion.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.AnswerQuestion.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize(Policy = "OnlyStudent")]
    public class AnswerQuestionController(IMediator mediator) : ControllerBase
    {
        [HttpPut("StudentSaveAnswer/{AttemptId:guid}")]
        public async Task<ActionResult<EndpointResponse>> SaveAnswer(
            [FromRoute] Guid AttemptId,
            [FromBody] SaveAnswerRequestViewModel model,
            CancellationToken cancellationToken)
        {
            if (!User.TryGetUserId(out var studentId))
                return Unauthorized(EndpointResponse.Fail(401, "Invalid student identity."));

            var result = await mediator.Send(
                new SaveAnswerOrchestrator(
                    AttemptId,
                    studentId,
                    model.QuestionId,
                    model.SelectedOptionId,
                    model.ExpectedNavigationVersion ?? -1,
                    model.ExpectedAnsweredAt),
                cancellationToken);

            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse.Fail(result.StatusCode, "Failed to save the answer.", result.Errors));
            }

            return NoContent();
        }
    }
}
