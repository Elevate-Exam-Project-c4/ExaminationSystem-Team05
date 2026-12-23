using exam_system.Common.Enums;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

internal sealed class CreateQuizAttemptOrchestratorHandler(IMediator mediator)
    : IRequestHandler<CreateQuizAttemptOrchestrator, RequestResponse<StartAttemptOutcomeDto>>
{
    public async Task<RequestResponse<StartAttemptOutcomeDto>> Handle(
        CreateQuizAttemptOrchestrator request, CancellationToken cancellationToken)
    {
        var quizResult = await mediator.Send(new GetQuizStartDataQuery(request.QuizId, request.StudentId),
            cancellationToken);

        if (!quizResult.Success)
            return RequestResponse<StartAttemptOutcomeDto>.Fail(quizResult.StatusCode, quizResult.Errors);

        if (quizResult.Data is not { } quiz)
            return RequestResponse<StartAttemptOutcomeDto>.Fail(500);

        var activeResult = await mediator.Send(new GetActiveStudentAttemptQuery(request.StudentId),
            cancellationToken);

        if (!activeResult.Success)
            return RequestResponse<StartAttemptOutcomeDto>.Fail(activeResult.StatusCode, activeResult.Errors);

        var now = DateTime.UtcNow;

        if (activeResult.Data is { } active)
        {
            // A deadline can pass between the initial expiry sweep and this transaction.
            if (active.Deadline <= now)
                return new RequestResponse<StartAttemptOutcomeDto>
                {
                    Success = false,
                    StatusCode = 409,
                    Data = new(active.AttemptId, active.Deadline, false, true),
                    Errors = new Dictionary<string, string[]>
                    {
                        ["Attempt"] = ["An expired attempt must be finalized before starting."]
                    }
                };

            // Continuing a saved attempt is independent of the quiz entry window.
            if (active.QuizId == request.QuizId)
                return RequestResponse<StartAttemptOutcomeDto>.Ok(
                    new(active.AttemptId, active.Deadline, false));

            return Fail(409, "Another quiz attempt is in progress.");
        }

        if (!quiz.IsEnrolled)
            return Fail(403, "Enrollment in this diploma is required.");

        if (quiz.Status != QuizStatus.Published)
            return Fail(409, "Quiz is not published.");

        if (now < quiz.StartDate || now >= quiz.EndDate)
            return Fail(409, "The quiz is outside its entry window.");

        if (quiz.MaxAttempts.HasValue && quiz.FinalizedAttempts >= quiz.MaxAttempts.Value)
            return Fail(409, "The maximum number of attempts has been reached.");

        // Reuse publication readiness rules for legacy or inconsistent live content.
        var readiness = await mediator.Send(new CheckQuizReadinessQueryOrchestrator(quiz.QuizId),
            cancellationToken);

        if (!readiness.Success)
            return RequestResponse<StartAttemptOutcomeDto>.Fail(readiness.StatusCode, readiness.Errors);

        if (readiness.Data is not { IsReady: true })
            return Fail(409, "The published quiz has invalid assessment settings or question content.");

        // The readiness query may take time. Recheck the entry boundary at creation.
        now = DateTime.UtcNow;
        if (now < quiz.StartDate || now >= quiz.EndDate)
            return Fail(409, "The quiz is outside its entry window.");

        var created = await mediator.Send(new CreateQuizAttemptCommand(request.StudentId, quiz, now),
            cancellationToken);

        if (!created.Success)
            return RequestResponse<StartAttemptOutcomeDto>.Fail(created.StatusCode, created.Errors);

        return RequestResponse<StartAttemptOutcomeDto>.Ok(
            new(created.Data, now.AddMinutes(quiz.DurationMinutes), true), 201);
    }

    private static RequestResponse<StartAttemptOutcomeDto> Fail(int statusCode, string message)
        => RequestResponse<StartAttemptOutcomeDto>.Fail(statusCode, new Dictionary<string, string[]>
        {
            ["QuizId"] = [message]
        });

}
