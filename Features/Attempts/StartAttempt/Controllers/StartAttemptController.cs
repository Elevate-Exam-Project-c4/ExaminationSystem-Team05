using exam_system.Domain.Constants;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Attempts.StartAttempt.ViewModels;
using exam_system.Features.BaseControllers;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.StartAttempt.Controllers;
[Authorize(Roles = "Student")]
public class StartAttemptController(IMediator mediator) : BaseController
{
    [HttpPost("api/quizzes/{quizId:guid}/attempts")]
    public async Task<ActionResult<EndpointResponse<StartAttemptViewModel>>> Start(Guid quizId, CancellationToken ct)
    {
        var result = await mediator.Send(new StartAttemptOrchestrator(quizId), ct);

            if (!result.Success) return StatusCode(result.StatusCode, EndpointResponse<StartAttemptViewModel>.Fail(result.StatusCode, "Failed to Start The Current Quiz", result.Errors));
        var vm = new StartAttemptViewModel(result.Data!.AttemptId, result.Data.IsExisting);

        return StatusCode(result.StatusCode, 
            EndpointResponse<StartAttemptViewModel>.Ok(vm, result.StatusCode, result.Data.IsExisting ? "An attempt for this quiz is already in progress. Resume it." : "Attempt started successfully."));
    }

    [HttpGet("api/quizzes/{quizId:guid}/start-details")]
    public async Task<ActionResult<EndpointResponse<QuizDetailsViewModel>>> Details(Guid quizId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetQuizDetailsQuery(quizId), ct);
        if (!result.Success) return StatusCode(result.StatusCode, EndpointResponse<QuizDetailsViewModel>.Fail(result.StatusCode, "Failed to load the quiz", result.Errors));

        var d = result.Data!;
        var vm = new QuizDetailsViewModel(d.QuizId, d.Title, d.Instructions, d.StartDate, d.EndDate,
            d.DurationMinutes, d.QuestionCount, d.PassScore, d.MaxAttempts, d.RemainingAttempts);

        return StatusCode(result.StatusCode, EndpointResponse<QuizDetailsViewModel>.Ok(vm, result.StatusCode, "Quiz details loaded."));
    }

    [HttpGet("api/attempts/{attemptId:guid}/first-question")]
    public async Task<ActionResult<EndpointResponse<FirstQuestionViewModel>>> FirstQuestion(Guid attemptId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetFirstQuestionQuery(attemptId), ct);
        if (!result.Success) return StatusCode(result.StatusCode, EndpointResponse<FirstQuestionViewModel>.Fail(result.StatusCode, "Failed to load the first question", result.Errors));

        var d = result.Data!;
        var vm = new FirstQuestionViewModel(d.AttemptId, d.QuizId, d.QuizTitle, d.StartTime, d.Deadline,
            d.DurationMinutes, d.ServerTime, d.TotalQuestions, d.AnsweredCount, d.QuestionId, d.Text,
            d.Options.Select(o => new FirstQuestionOptionViewModel(o.OptionId, o.Text)).ToList(),
            d.SelectedOptionId, d.HasPrevious, d.HasNext, d.NavigationVersion, d.AnswersVersion);

        return StatusCode(result.StatusCode, EndpointResponse<FirstQuestionViewModel>.Ok(vm, result.StatusCode, "First question loaded."));
    }
}
