using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Attempts.GetAttemptResults.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.GetAttemptResults.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OnlyStudent")]
    public class GetAttemptResultsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;

        [HttpGet("{attemptId:guid}/results")]
        public async Task<ActionResult<EndpointResponse<AttemptResultViewModel>>> GetAttemptResults(
        [FromRoute] Guid attemptId,
        CancellationToken cancellationToken)
        {
            if (!User.TryGetUserId(out var studentId))
            {
                return Unauthorized(
                    EndpointResponse.Fail(401, "Invalid student identity."));
            }

            var result = await mediator.Send(
                new GetAttemptResultsQuery(attemptId, studentId),
                cancellationToken);

            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<AttemptResultViewModel>.Fail(
                        result.StatusCode,
                        "Failed to retrieve attempt results.",
                        result.Errors));
            }

            var viewModel = result.Data!;

            var questions = viewModel.Questions?
                .Select(question => new AttemptQuestionResultViewModel(
                    QuestionNumber: question.QuestionNumber,
                    QuestionText: question.QuestionText,
                    Options: question.Options
                        .Select(option => new AttemptOptionResultViewModel(
                            OptionId: option.OptionId,
                            Text: option.Text,
                            IsCorrect: option.IsCorrect))
                        .ToList(),
                    SelectedOptionId: question.SelectedOptionId,
                    IsCorrect: question.IsCorrect,
                    CorrectOptionId: question.CorrectOptionId,
                    Explanation: question.Explanation))
                .ToList();

            var response = new AttemptResultViewModel(
                AttemptId: viewModel.AttemptId,
                Status: viewModel.Status,
                Score: viewModel.Score,
                Passed: viewModel.Passed,
                BestScore: viewModel.BestScore,
                SubmittedAt: viewModel.SubmittedAt,
                ReviewReleaseAt: viewModel.ReviewReleaseAt,
                IsReviewAvailable: viewModel.IsReviewAvailable,
                Questions: questions);

            return Ok(EndpointResponse<AttemptResultViewModel>.Ok(
                response,
                StatusCodes.Status200OK,
                "Attempt results retrieved successfully."));
        }
    } 
}
