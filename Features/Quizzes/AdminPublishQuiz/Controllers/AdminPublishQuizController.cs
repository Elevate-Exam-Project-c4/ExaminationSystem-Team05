using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.VMS;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Controllers;

[ApiController]
[Route("api/admin/quizzes/{quizId:guid}/publish")]
[Authorize(Roles = "Admin")]
public sealed class AdminPublishQuizController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EndpointResponse<QuizReadinessViewModel>>> Publish(
        [FromRoute] Guid quizId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PublishQuizOrchestrator(quizId), cancellationToken);

        var dto = result.Data;
        var viewModel = dto is null ? null : new QuizReadinessViewModel
        {
            QuizId = dto.QuizId,
            Title = dto.Title,
            Status = dto.Status,
            IsReady = dto.IsReady,
            PassedCount = dto.PassedCount,
            FailedCount = dto.FailedCount,
            Checks = dto.Checks.Select(check => new ReadinessCheckViewModel
            {
                Code = check.Code,
                Title = check.Title,
                Passed = check.Passed,
                Issues = check.Issues.Select(issue => new ReadinessIssueViewModel
                {
                    QuestionId = issue.QuestionId,
                    ChoiceId = issue.ChoiceId,
                    Message = issue.Message
                }).ToList()
            }).ToList()
        };

        if (!result.Success)
            return StatusCode(result.StatusCode, new EndpointResponse<QuizReadinessViewModel>
            {
                Success = false,
                StatusCode = result.StatusCode,
                Message = "Quiz publication failed.",
                Errors = result.Errors,
                Data = viewModel
            });

        return Ok(EndpointResponse<QuizReadinessViewModel>.Ok(viewModel!, 200, "Quiz published."));
    }
}
