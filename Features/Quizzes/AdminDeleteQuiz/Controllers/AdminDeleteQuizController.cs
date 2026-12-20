using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Controllers
{
    [Route("api/admin/quizzes/{quizId:guid}")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminDeleteQuizController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;

        [HttpDelete]
        public async Task<ActionResult<EndpointResponse<bool>>> DeleteQuiz([FromRoute] Guid quizId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteQuizCommand(quizId), cancellationToken);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, EndpointResponse<bool>.Fail(result.StatusCode, "Failed to Delete Quiz", result.Errors));
            }
            return StatusCode(result.StatusCode, EndpointResponse<bool>.Ok(result.Data, result.StatusCode));
        }

    }
}
