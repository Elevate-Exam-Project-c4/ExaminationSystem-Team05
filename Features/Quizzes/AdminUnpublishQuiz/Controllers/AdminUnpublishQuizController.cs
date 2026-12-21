using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Controllers;

[ApiController]
[Route("api/admin/quizzes/{quizId:guid}/unpublish")]
[Authorize(Roles = "Admin")]
public sealed class AdminUnpublishQuizController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EndpointResponse<Guid>>> Unpublish(
        [FromRoute] Guid quizId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UnpublishQuizOrchestrator(quizId), cancellationToken);

        if (!result.Success)
            return StatusCode(result.StatusCode, EndpointResponse<Guid>.Fail(
                result.StatusCode, "Quiz unpublication failed.", result.Errors));

        return Ok(EndpointResponse<Guid>.Ok(result.Data, 200, "Quiz unpublished."));
    }
}
