using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Controllers
{
    [Authorize(Policy = "OnlyAdmin")]
    [ApiController]
    [Route("api/admin/questions")]
    public class AdminManageQuestionsController (IMediator mediator) : ControllerBase
    {
        // 1. Create: Question/api/AdminManageQuestions
        [HttpPost]
        public async Task<IActionResult>CreateQuestion(
             [FromBody] CreateQuestionDto dto,
             CancellationToken cancellationToken)
        {
            var  response = await mediator.Send(new CreateQuestion { Text = dto.Text, Explanation = dto.Explanation }, cancellationToken);

            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetQuestion), new { id = response.Data }, response.Data);
        }

        // 2. Update: Question /api/AdminManageQuestions/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult>UpdateQuestion(
             Guid id, [FromBody] UpdateQuestionDto dto ,
            CancellationToken cancellationToken)
        {
            var response = await mediator.Send(new UpdateQuestion { QuestionId = id, Text = dto.Text, Explanation = dto.Explanation }, cancellationToken);
            return StatusCode(response.StatusCode, response);
        }

        // 3. Delete: Question /api/AdminManageQuestions/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult>DeleteQuestion(Guid id,CancellationToken cancellationToken)
        {
            var response = await mediator.Send(new DeleteQuestion { QuestionId = id }, cancellationToken);
            return StatusCode(response.StatusCode, response);
        }

        // 4. Search: Question text /api/AdminManageQuestions?search=...
        [HttpGet]
        public async Task<IActionResult>SearchQuestions(
            [FromQuery] string? search,
            CancellationToken cancellationToken,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 5)
        {
            var response = await mediator.Send(new SearchQuestions(search, page, pageSize), cancellationToken);
            return StatusCode(response.StatusCode, response);
        }

        // 5. Search by QuestionID /api/AdminManageQuestions/{id:guid}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetQuestion(Guid id, CancellationToken cancellationToken)
        {
            var response = await mediator.Send(new GetQuestion(id), cancellationToken);
            return StatusCode(response.StatusCode, response);
        }
    }
}
