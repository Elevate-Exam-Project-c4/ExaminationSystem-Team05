using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.VMS;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Controllers
{
    [ApiController]
    [Route("api/admin/quizzes")]
    [Authorize(Roles = "Admin")]
    public class AdminQuizReadinessController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{id:guid}/readiness")]
        public async Task<IActionResult> CheckReadiness(
            [FromRoute] CheckQuizReadinessVM vm,
            CancellationToken cancellationToken)
        {
            var response = await mediator.Send(new CheckQuizReadinessQuery(vm.QuiazId), cancellationToken);

            return StatusCode(response.StatusCode, response);
        }
    }
}
