using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Controllers
{
    [Authorize(Policy = "OnlyAdmin")]
    [ApiController]
    [Route("api")]
    public class AdminConfigureQuizQuestionsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("AdminViewQuizQuestions/{QuizId:guid}")]
        public async Task<ActionResult<EndpointResponse<QuizQuestionConfigurationViewModel>>> ViewQuizQuestions(
            [FromRoute] Guid QuizId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new ViewQuizQuestionsQuery(QuizId), cancellationToken);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<QuizQuestionConfigurationViewModel>.Fail(
                        result.StatusCode, "Failed to retrieve quiz questions", result.Errors));
            }

            var configuration = result.Data!;
            var response = new QuizQuestionConfigurationViewModel
            {
                QuizId = configuration.QuizId,
                Questions = configuration.Questions.Select(q => new QuizQuestionViewModel
                {
                    QuestionId = q.QuestionId,
                    QuestionText = q.QuestionText,
                    OrderIndex = q.OrderIndex
                }).ToList()
            };

            return StatusCode(result.StatusCode,
                EndpointResponse<QuizQuestionConfigurationViewModel>.Ok(response, result.StatusCode, "Success"));
        }

        [HttpPut("AdminConfigureQuizQuestions/{QuizId:guid}")]
        public async Task<ActionResult<EndpointResponse<Guid>>> ConfigureQuizQuestions(
            [FromRoute] Guid QuizId,
            [FromBody] ConfigureQuizQuestionsRequestViewModel model,
            CancellationToken cancellationToken)
        {
            // TODO: integrate EXAM-16 readiness

            if (model.Questions is null)
            {
                return BadRequest(EndpointResponse<Guid>.Fail(400, "Invalid quiz questions",
                    new Dictionary<string, string[]>
                    {
                        [nameof(model.Questions)] = ["Questions must be provided. Send an empty array to clear the quiz."]
                    }));
            }

            if (model.Questions.Any(q => q is null))
            {
                return BadRequest(EndpointResponse<Guid>.Fail(400, "Invalid quiz questions",
                    new Dictionary<string, string[]>
                    {
                        [nameof(model.Questions)] = ["Each question entry must be provided."]
                    }));
            }

            var questions = model.Questions.
                Select(q => new QuizQuestionItemDto { QuestionId = q.QuestionId, OrderIndex = q.OrderIndex }).ToArray();

            var result = await mediator.Send(
                new ConfigureQuizQuestionsOrchestrator(QuizId, questions), cancellationToken);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode,
                    EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to configure quiz questions", result.Errors));
            }

            return StatusCode(result.StatusCode,
                EndpointResponse<Guid>.Ok(result.Data, result.StatusCode, "Success"));
        }
    }
}