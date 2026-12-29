using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Controllers;

[Route("api/admin/quizzes")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminGetQuizDetailController(IMediator mediator) : ControllerBase
{
    [HttpGet("{quizId:guid}")]
    public async Task<ActionResult<EndpointResponse<AdminQuizDetailViewModel>>> GetById(
        [FromRoute] Guid quizId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AdminGetQuizDetailQuery(quizId), cancellationToken);

        if (!result.Success)
        {
            return StatusCode(
                result.StatusCode,
                EndpointResponse<AdminQuizDetailViewModel>.Fail(
                    result.StatusCode,
                    result.StatusCode == StatusCodes.Status404NotFound
                        ? "Quiz not found."
                        : "Failed to retrieve quiz details.",
                    result.Errors));
        }

        var data = result.Data!;
        var viewModel = new AdminQuizDetailViewModel
        {
            QuizId = data.QuizId,
            DiplomaId = data.DiplomaId,
            Title = data.Title,
            Instructions = data.Instructions,
            StartDate = data.StartDate,
            EndDate = data.EndDate,
            DurationMinutes = data.DurationMinutes,
            PassScore = data.PassScore,
            MaximumAttempts = data.MaximumAttempts
        };

        return Ok(EndpointResponse<AdminQuizDetailViewModel>.Ok(
            viewModel,
            StatusCodes.Status200OK,
            "Quiz details retrieved successfully."));
    }
}
