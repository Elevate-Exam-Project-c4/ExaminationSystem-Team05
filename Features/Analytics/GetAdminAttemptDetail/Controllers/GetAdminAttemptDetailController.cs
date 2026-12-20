using exam_system.Features.Analytics.GetAdminAttemptDetail.Queries;
using exam_system.Features.Analytics.GetAdminAttemptDetail.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.GetAdminAttemptDetail.Controllers;

[Route("api/admin/attempts")]
[ApiController]
[Authorize(Roles = "Admin")]
public class GetAdminAttemptDetailController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{attemptId:guid}")]
    public async Task<ActionResult<EndpointResponse<AdminAttemptDetailViewModel>>> GetAdminAttemptDetail(
        Guid attemptId,
        CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(new GetAdminAttemptDetailQuery(attemptId), cancellationToken);

        if (!response.Success)
        {
            return StatusCode(
                response.StatusCode,
                EndpointResponse<AdminAttemptDetailViewModel>.Fail(
                    response.StatusCode,
                    response.StatusCode == StatusCodes.Status404NotFound
                        ? "Attempt was not found."
                        : "Failed to retrieve attempt details.",
                    response.Errors));
        }

        var data = response.Data!;
        var viewModel = new AdminAttemptDetailViewModel
        {
            AttemptId = data.AttemptId,
            StudentId = data.StudentId,
            QuizId = data.QuizId,
            QuizTitle = data.QuizTitle,
            PassScore = data.PassScore,
            Status = data.Status,
            StartTime = data.StartTime,
            Deadline = data.Deadline,
            SubmittedAt = data.SubmittedAt,
            Score = data.Score,
            Passed = data.Passed,
            Questions = data.Questions
                .Select(q => new AdminAttemptQuestionDetailViewModel
                {
                    QuestionId = q.QuestionId,
                    OrderIndex = q.OrderIndex,
                    Text = q.Text,
                    SelectedOptionId = q.SelectedOptionId,
                    AnsweredAt = q.AnsweredAt,
                    CorrectOptionId = q.CorrectOptionId,
                    IsCorrect = q.IsCorrect,
                    Explanation = q.Explanation,
                    Options = q.Options
                        .Select(o => new AdminAttemptOptionDetailViewModel
                        {
                            OptionId = o.OptionId,
                            OrderIndex = o.OrderIndex,
                            Text = o.Text,
                            IsCorrect = o.IsCorrect
                        })
                        .ToList()
                })
                .ToList()
        };

        return Ok(EndpointResponse<AdminAttemptDetailViewModel>.Ok(
            viewModel,
            StatusCodes.Status200OK,
            "Attempt details retrieved successfully."));
    }
}
