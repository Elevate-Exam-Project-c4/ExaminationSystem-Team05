using exam_system.Features.Attempts.NavigateQuizQuestions.Orchestrators;
using exam_system.Features.Attempts.NavigateQuizQuestions.ViewModels;
using exam_system.Features.Attempts.StartAttempt.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Controllers;

[ApiController]
[Route("api/student/attempts/{attemptId:guid}/navigate")]
[Authorize(Policy = "OnlyStudent")]
public sealed class NavigateQuestionController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EndpointResponse<CurrentAttemptQuestionViewModel>>> Navigate(
        [FromRoute] Guid attemptId, [FromBody] NavigateQuestionViewModel model,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var studentId))
            return Unauthorized(EndpointResponse.Fail(401, "Invalid student identity."));

        var result = await mediator.Send(new NavigateQuestionOrchestrator(
            attemptId, studentId, model.CurrentQuestionId, model.ExpectedNavigationVersion ?? -1,
            model.Action, model.TargetQuestionNumber), cancellationToken);

        if (!result.Success)
            return StatusCode(result.StatusCode, EndpointResponse<CurrentAttemptQuestionViewModel>.Fail(
                result.StatusCode, "Cannot navigate the attempt.", result.Errors));

        if (result.Data is not { } question)
            return StatusCode(500, EndpointResponse<CurrentAttemptQuestionViewModel>.Fail(
                500, "Question result is missing. Resume the attempt to reload its saved position."));

        var viewModel = new CurrentAttemptQuestionViewModel(
            question.AttemptId, question.QuizId, question.QuizTitle, question.StartTime,
            question.Deadline, question.DurationMinutes, question.ServerTime,
            question.TotalQuestions, question.AnsweredCount, question.NavigationVersion,
            question.QuestionId, question.QuestionNumber, question.QuestionText,
            question.Options.Select(o => new CurrentAttemptOptionViewModel(o.OptionId, o.Text)).ToList(),
            question.SelectedOptionId, question.AnsweredAt, question.HasPrevious, question.HasNext);

        return Ok(EndpointResponse<CurrentAttemptQuestionViewModel>.Ok(viewModel, 200, "Question retrieved."));
    }
}
