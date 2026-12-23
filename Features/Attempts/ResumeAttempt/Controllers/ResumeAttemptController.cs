using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using exam_system.Features.Attempts.ResumeAttempt.ViewModels;
using exam_system.Features.Attempts.StartAttempt.ViewModels;
using exam_system.Features.Attempts.SubmitAttempt.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.ResumeAttempt.Controllers;

[ApiController]
[Route("api/student/attempts/{attemptId:guid}/resume")]
[Authorize(Policy = "OnlyStudent")]
public sealed class ResumeAttemptController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<EndpointResponse<ResumeAttemptViewModel>>> Resume(
        [FromRoute] Guid attemptId, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var studentId))
            return Unauthorized(EndpointResponse.Fail(401, "Invalid student identity."));

        var result = await mediator.Send(new ResumeAttemptOrchestrator(attemptId, studentId),
            cancellationToken);

        if (!result.Success)
            return StatusCode(result.StatusCode, EndpointResponse<ResumeAttemptViewModel>.Fail(
                result.StatusCode, "Cannot resume the attempt.", result.Errors));

        if (result.Data is not { } data)
            return StatusCode(500, EndpointResponse<ResumeAttemptViewModel>.Fail(
                500, "Attempt result is missing."));

        CurrentAttemptQuestionViewModel? question = null;
        if (data.CurrentQuestion is { } current)
        {
            question = new CurrentAttemptQuestionViewModel(
                current.AttemptId, current.QuizId, current.QuizTitle, current.StartTime,
                current.Deadline, current.DurationMinutes, current.ServerTime, current.TotalQuestions,
                current.AnsweredCount, current.NavigationVersion, current.QuestionId,
                current.QuestionNumber, current.QuestionText,
                current.Options.Select(o => new CurrentAttemptOptionViewModel(o.OptionId, o.Text)).ToList(),
                current.SelectedOptionId, current.AnsweredAt, current.HasPrevious, current.HasNext);
        }

        AttemptSubmissionSummaryViewModel? summary = null;
        if (data.FinalizedSummary is { } finalized)
        {
            summary = new AttemptSubmissionSummaryViewModel(
                finalized.AttemptId, finalized.Status, finalized.Score, finalized.Passed,
                finalized.PassScoreSnapshot, finalized.TotalQuestions, finalized.AnsweredQuestions,
                finalized.UnansweredQuestions, AsUtc(finalized.SubmittedAt), finalized.BestScore,
                AsUtc(finalized.ReviewReleaseAt), finalized.IsReviewAvailable);
        }

        return Ok(EndpointResponse<ResumeAttemptViewModel>.Ok(
            new(data.AttemptId, data.IsFinalized, question, summary), 200,
            data.IsFinalized ? "Attempt has been finalized." : "Attempt resumed."));
    }

    private static DateTime? AsUtc(DateTime? value)
        => value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : null;
}
