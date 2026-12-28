using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Controllers;

[Route("api/admin/quizzes")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminUpdateQuizController(IMediator mediator) : ControllerBase
{
    [HttpPut("{quizId:guid}")]
    public async Task<ActionResult<EndpointResponse<Guid>>> Update(
        [FromRoute] Guid quizId,
        [FromBody] AdminUpdateQuizViewModel model,
        CancellationToken cancellationToken)
    {
        var command = new AdminUpdateQuizCommand(
            quizId,
            model.Title,
            model.Instructions,
            model.StartDate,
            model.EndDate,
            model.DurationMinutes,
            model.PassScore,
            model.MaximumAttempts);

        var result = await mediator.Send(command, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(
                result.StatusCode,
                EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to update quiz.", result.Errors));
        }

        return StatusCode(
            result.StatusCode,
            EndpointResponse<Guid>.Ok(result.Data, result.StatusCode, "Quiz updated successfully."));
    }
}
