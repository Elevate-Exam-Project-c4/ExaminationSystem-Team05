using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Shared;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminManageQuestionsController : ControllerBase
    {
        private readonly AdminManageQuestionsOrchestrator _orchestrator;

        public AdminManageQuestionsController(AdminManageQuestionsOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        // 1. Create: Question/api/AdminManageQuestions
        [HttpPost]
        public async Task<ActionResult> CreateQuestion(
             [FromBody] CreateQuestionDto dto,
             CancellationToken cancellationToken)
        {
            RequestResponse<Guid> response = await _orchestrator.CreateQuestionAsync(dto, cancellationToken);

            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetQuestion), new { id = response.Data }, response.Data);
        }

        // 2. Update: Question /api/AdminManageQuestions/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Guid>> UpdateQuestion(
            [FromRoute] Guid id,
            [FromBody] UpdateQuestionDto dto,
            CancellationToken cancellationToken)
        {
            var resultId = await _orchestrator.UpdateQuestionAsync(id, dto, cancellationToken);
            return Ok(resultId);
        }

        // 3. Delete: Question /api/AdminManageQuestions/{id}
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Guid>> DeleteQuestion(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var resultId = await _orchestrator.DeleteQuestionAsync(id, cancellationToken);
            return Ok(resultId);
        }

        // 4. Search: Question text /api/AdminManageQuestions?search=...
        [HttpGet]
        public async Task<ActionResult<List<QuestionDto>>> SearchQuestions(
            [FromQuery] string? search,
            CancellationToken cancellationToken)
        {
            var result = await _orchestrator.SearchQuestionsAsync(search, cancellationToken);
            return Ok(result);
        }

        // 5. Search by QuestionID /api/AdminManageQuestions/{id:guid}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<QuestionDto>> GetQuestion(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _orchestrator.GetQuestionAsync(id, cancellationToken);
            return Ok(result);
        }
    }
}
