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
    [Route("api/admin/questions")]
    public class AdminManageQuestionsController(IMediator mediator) : ControllerBase
    {
        // 1. Create
        [HttpPost]
        public async Task<ActionResult<EndpointResponse<Guid>>> CreateQuestion(
            [FromBody] CreateQuestionRequestViewModel model,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new CreateQuestionOrchestrator(model.Text ?? string.Empty, model.Explanation),
                cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to create question", result.Errors));
            }

            return CreatedAtAction(
                nameof(GetQuestion),
                new { id = result.Data },
                EndpointResponse<Guid>.Ok(result.Data, result.StatusCode, "Question created successfully"));
        }

        // 2. Update
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<EndpointResponse<Guid>>> UpdateQuestion(
            [FromRoute] Guid id,
            [FromBody] UpdateQuestionRequestViewModel model,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new UpdateQuestionOrchestrator(id, model.Text ?? string.Empty, model.Explanation),
                cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to update question", result.Errors));
            }

            return StatusCode(result.StatusCode,
                EndpointResponse<Guid>.Ok(id, result.StatusCode, "Question updated successfully"));
        }

        // 3. Delete
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<EndpointResponse<Guid>>> DeleteQuestion(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteQuestionOrchestrator(id), cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to delete question", result.Errors));
            }

            return StatusCode(result.StatusCode,
                EndpointResponse<Guid>.Ok(id, result.StatusCode, "Question deleted successfully"));
        }

        // 4. Search (paged)
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PagedQuestionsViewModel>>> SearchQuestions(
            [FromQuery] string? search,
            CancellationToken cancellationToken,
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

        // 5. Get by id
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<EndpointResponse<QuestionViewModel>>> GetQuestion(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetQuestion(id), cancellationToken);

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