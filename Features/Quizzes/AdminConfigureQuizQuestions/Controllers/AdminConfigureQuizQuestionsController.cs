using Microsoft.AspNetCore.Authorization;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Controllers
{
    [Authorize(Policy = "OnlyAdmin")]
    [ApiController]
    [Route("api/admin/quizzes/{quizId:guid}/questions")]
    public class AdminConfigureQuizQuestionsController(IMediator mediator): ControllerBase
    {
        [HttpPut]
        public async Task<IActionResult> ConfigureQuizQuestions(
            Guid quizId,
            [FromBody] ConfigureQuizQuestionsCommand command,
            CancellationToken cancellationToken)
        {
            command.QuizId = quizId;

            var response = await mediator.Send(command, cancellationToken);
            return StatusCode(response.StatusCode, response);
        }
    }
}
