using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Controllers
{

    [ApiController]
    [Route("api/admin/questions/{questionId:guid}/options")]
    [Authorize(Roles = "Admin")]


    public class AdminConfigureQuestionOptionsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;

        [HttpGet]
        public async Task<ActionResult<EndpointResponse<QuestionOptionConfigurationViewModel>>> ViewQuestionsWithOptions
            ([FromRoute]Guid questionId , CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new ViewQuestionWithOptionsQuery(questionId), cancellationToken);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, EndpointResponse<QuestionOptionConfigurationViewModel>.
                    Fail(result.StatusCode, "Failed to Retrieve Question Configurations", result.Errors));
            }
            var configuration = result.Data!;
            var response = new QuestionOptionConfigurationViewModel
            {
                QuestionId = configuration.QuestionId,
                Options = configuration.Options.Select(o => new QuestionOptionViewModel
                {
                    OptionId = o.OptionId,
                    OptionText = o.OptionText,
                    OrderIndex = o.OrderIndex,
                    IsCorrect = o.IsCorrect
                }).ToList()
            }; 
            return StatusCode(result.StatusCode, EndpointResponse<QuestionOptionConfigurationViewModel>.Ok(response, result.StatusCode, "Success"));
        }
        [HttpPut]
        public async Task<ActionResult<EndpointResponse<Guid>>> ReplaceQuestionOptions(
            [FromRoute]Guid QuestionId,
            [FromBody] ReplaceQuestionOptionsRequestViewModel model,
            CancellationToken cancellationToken)
        {
            if (model.Options?.Any(option => option is null) == true)
            {
                return BadRequest(EndpointResponse<Guid>.Fail(
                    400,
                    "Invalid question options",
                    new Dictionary<string, string[]>
                    {
                        [nameof(model.Options)] = ["Each option entry must be provided."]
                    }));
            }
            var options = model.Options?.Select(option => new QuestionOptionInput(option.OptionId, option.OrderIndex, option.IsCorrect)).ToArray() ?? [];
            var result = await mediator.Send(new ReplaceQuestionOptionsOrchestrator(QuestionId,options),cancellationToken);
            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<Guid>.Fail(
                        result.StatusCode, "Failed to replace question options", result.Errors));
            }

            return StatusCode(
                result.StatusCode,
                EndpointResponse<Guid>.Ok(result.Data, result.StatusCode));

        }

    }
}
