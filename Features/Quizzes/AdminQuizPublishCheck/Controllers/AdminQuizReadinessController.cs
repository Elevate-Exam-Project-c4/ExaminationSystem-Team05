using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.VMS;
using exam_system.Features.Shared;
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
            [FromRoute(Name = "id")] Guid quizId, CancellationToken cancellationToken)
        {
            var response = await mediator.Send(
                new CheckQuizReadinessQueryOrchestrator(quizId), cancellationToken);

            if (!response.Success)
            {
                return StatusCode(
                    response.StatusCode,
                    EndpointResponse<QuizReadinessViewModel>.Fail(/* errors من response.Errors */));
            }

            var dto = response.Data!;
            var viewModel = new QuizReadinessViewModel
            {
                QuizId = dto.QuizId,
                Title = dto.Title,
                Status = dto.Status,
                IsReady = dto.IsReady,
                PassedCount = dto.PassedCount,
                FailedCount = dto.FailedCount,
                Checks = dto.Checks.Select(c => new ReadinessCheckViewModel
                {
                    Code = c.Code,
                    Title = c.Title,
                    Passed = c.Passed,
                    Issues = c.Issues.Select(i => new ReadinessIssueViewModel
                    {
                        QuestionId = i.QuestionId,
                        ChoiceId = i.ChoiceId,
                        Message = i.Message
                    }).ToList()
                }).ToList()
            };

            return StatusCode(
                response.StatusCode,
                EndpointResponse<QuizReadinessViewModel>.Ok(viewModel));
        }
    }
}
