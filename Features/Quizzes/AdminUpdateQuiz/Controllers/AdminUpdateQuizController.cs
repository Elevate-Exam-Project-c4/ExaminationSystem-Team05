using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.DTOs;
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
        var dto = new AdminUpdateQuizDTO
        {
            QuizId = quizId,
            Title = model.Title,
            Instructions = model.Instructions,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            DurationMinutes = model.DurationMinutes,
            PassScore = model.PassScore,
            MaximumAttempts = model.MaximumAttempts
        };

        var result = await mediator.Send(new AdminUpdateQuizCommand(dto), cancellationToken);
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
