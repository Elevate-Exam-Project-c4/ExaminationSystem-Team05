using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Attempts.StartAttempt.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.StartAttempt.Controllers;

[ApiController]
[Route("api/student/quizzes/{quizId:guid}/start")]
[Authorize(Policy = "OnlyStudent")]
public sealed class StartQuizAttemptController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EndpointResponse<StartAttemptViewModel>>> Start(
        [FromRoute] Guid quizId, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var studentId))
            return Unauthorized(EndpointResponse.Fail(401, "Invalid student identity."));

        var result = await mediator.Send(new StartQuizAttemptOrchestrator(quizId, studentId), cancellationToken);

        if (!result.Success)
            return StatusCode(result.StatusCode, EndpointResponse<StartAttemptViewModel>.Fail(
                result.StatusCode, "Cannot start the quiz.", result.Errors));

        if (result.Data is not { } outcome)
            return StatusCode(500, EndpointResponse<StartAttemptViewModel>.Fail(500, "Attempt result is missing."));

        if (!outcome.Created)
            return Ok(EndpointResponse<StartAttemptViewModel>.Ok(
                new(outcome.AttemptId, true, null), 200, "Existing attempt. Resume to continue."));

        var questionResult = await mediator.Send(
            new GetCurrentAttemptQuestionQuery(outcome.AttemptId, studentId), cancellationToken);

        if (!questionResult.Success || questionResult.Data is null)
        {
            // The attempt has committed even if reading its first question fails.
            var status = questionResult.Success ? 500 : questionResult.StatusCode;
            return StatusCode(status, new EndpointResponse<StartAttemptViewModel>
            {
                StatusCode = status,
                Success = false,
                Message = "Attempt created. Resume it to retrieve the saved question.",
                Errors = questionResult.Errors,
                Data = new(outcome.AttemptId, true, null)
            });
        }

        var question = questionResult.Data;
        var viewModel = new CurrentAttemptQuestionViewModel(
            question.AttemptId, question.QuizId, question.QuizTitle, question.StartTime,
            question.Deadline, question.DurationMinutes, question.ServerTime,
            question.TotalQuestions, question.AnsweredCount, question.NavigationVersion,
            question.QuestionId, question.QuestionNumber, question.QuestionText,
            question.Options.Select(o => new CurrentAttemptOptionViewModel(o.OptionId, o.Text)).ToList(),
            question.SelectedOptionId, question.AnsweredAt, question.HasPrevious, question.HasNext);

        return StatusCode(201, EndpointResponse<StartAttemptViewModel>.Ok(
            new(outcome.AttemptId, false, viewModel), 201, "Quiz attempt created."));
    }
}
