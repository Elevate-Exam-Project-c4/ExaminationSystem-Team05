using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminCreateQuiz.DTOs;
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
        var dto = new AdminCreateQuizDTO
        {
            DiplomaId = model.DiplomaId,
            Title = model.Title,
            Instructions = model.Instructions,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            DurationMinutes = model.DurationMinutes,
            PassScore = model.PassScore,
            MaximumAttempts = model.MaximumAttempts
        };

        var result = await mediator.Send(new AdminCreateQuizCommand(dto), cancellationToken);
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
