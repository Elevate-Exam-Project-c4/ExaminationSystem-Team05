using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Quizzes.AdminManageQuestions.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Controllers
{
    [Authorize(Policy = "OnlyAdmin")]
    [ApiController]
    [Route("api")]
    public class AdminManageQuestionsController(IMediator mediator) : ControllerBase
    {

        [HttpPost("AdminCreateQuestion")]
        public async Task<ActionResult<EndpointResponse<Guid>>> CreateQuestion(
            [FromBody] CreateQuestionRequestViewModel model,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
              new CreateQuestion { Text = model.Text ?? string.Empty, Explanation = model.Explanation },
                cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to create question", result.Errors));
            }

            return CreatedAtAction(
                nameof(GetQuestion),
                new { QuestionId = result.Data },
                EndpointResponse<Guid>.Ok(result.Data, result.StatusCode, "Question created successfully"));
        }

        [HttpPut("AdminUpdateQuestion/{QuestionId:guid}")]
        public async Task<ActionResult<EndpointResponse<Guid>>> UpdateQuestion(
            [FromRoute] Guid QuestionId,
            [FromBody] UpdateQuestionRequestViewModel model,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new UpdateQuestionOrchestrator(QuestionId, model.Text ?? string.Empty, model.Explanation),
                cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to update question", result.Errors));
            }

            return StatusCode(result.StatusCode,
                EndpointResponse<Guid>.Ok(QuestionId, result.StatusCode, "Question updated successfully"));
        }

        [HttpDelete("AdminDeleteQuestion/{QuestionId:guid}")]
        public async Task<ActionResult<EndpointResponse<Guid>>> DeleteQuestion(
            [FromRoute] Guid QuestionId,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteQuestionOrchestrator(QuestionId), cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to delete question", result.Errors));
            }

            return StatusCode(result.StatusCode,
                EndpointResponse<Guid>.Ok(QuestionId, result.StatusCode, "Question deleted successfully"));
        }

        [HttpGet("AdminSearchQuestions")]
        public async Task<ActionResult<EndpointResponse<PagedQuestionsViewModel>>> SearchQuestions(
            CancellationToken cancellationToken,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 5)
        {
            var result = await mediator.Send(new SearchQuestions(search, page, pageSize), cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<PagedQuestionsViewModel>.Fail(
                        result.StatusCode, "Failed to retrieve questions", result.Errors));
            }

            var paged = result.Data!;
            var viewModel = new PagedQuestionsViewModel(
                paged.Items.Select(ToViewModel).ToList(),
                paged.TotalCount,
                paged.PageIndex,
                paged.PageSize,
                paged.TotalPages);

            return StatusCode(result.StatusCode,
                EndpointResponse<PagedQuestionsViewModel>.Ok(viewModel, result.StatusCode, "Success"));
        }

        [HttpGet("AdminGetQuestionDetail/{QuestionId:guid}")]
        public async Task<ActionResult<EndpointResponse<QuestionViewModel>>> GetQuestion(
            [FromRoute] Guid QuestionId,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetQuestion(QuestionId), cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<QuestionViewModel>.Fail(
                        result.StatusCode, "Failed to retrieve question", result.Errors));
            }

            return StatusCode(result.StatusCode,
                EndpointResponse<QuestionViewModel>.Ok(ToViewModel(result.Data!), result.StatusCode, "Success"));
        }

        private static QuestionViewModel ToViewModel(QuestionDto dto) =>
            new(dto.Id, dto.Text, dto.Explanation, dto.CreatedAt, dto.UpdatedAt, dto.UsageCount, dto.IsConfigured);
    }
}