using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminCreateQuiz.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Controllers;

[Route("api/admin/quizzes")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminCreateQuizController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EndpointResponse<Guid>>> Create(
        [FromBody] AdminCreateQuizViewModel model,
        CancellationToken cancellationToken)
    {
        var orchestrator = new AdminCreateQuizOrchestrator(
            model.DiplomaId,
            model.Title,
            model.Instructions,
            model.StartDate,
            model.EndDate,
            model.DurationMinutes,
            model.PassScore,
            model.MaximumAttempts);

        var result = await mediator.Send(orchestrator, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(
                result.StatusCode,
                EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to create quiz", result.Errors));
        }

        return StatusCode(
            result.StatusCode,
            EndpointResponse<Guid>.Ok(result.Data, result.StatusCode, "Quiz created."));
    }
}
