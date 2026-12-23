using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.NavigateQuizQuestions.Commands;
using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Handlers;

internal sealed class NavigateQuestionCommandHandler(IGenericRepository<QuizAttempt> attemptRepo)
    : IRequestHandler<NavigateQuestionCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        NavigateQuestionCommand request, CancellationToken cancellationToken)
    {
        var state = await attemptRepo.GetAll().AsTracking()
            .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
            .Select(a => new
            {
                Attempt = a,
                Positions = a.Questions.Select(q => new { q.QuestionId, q.OrderIndex }).ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (state is null)
            return Fail(404, nameof(request.AttemptId), "Attempt not found.");

        var attempt = state.Attempt;

        if (attempt.StudentId != request.StudentId)
            return Fail(403, nameof(request.AttemptId), "Attempt does not belong to this student.");

        if (attempt.Status != AttemptStatus.InProgress)
            return Fail(409, nameof(request.AttemptId), "Attempt is no longer in progress.");

        if (attempt.Deadline <= DateTime.UtcNow)
            return Fail(409, NavigateQuestionCommand.ExpiredAttemptConflict, "The attempt deadline has passed.");

        var current = state.Positions.SingleOrDefault(q => q.OrderIndex == attempt.CurrentQuestionIndex);
        if (current is null)
            return Fail(500, nameof(request.AttemptId), "The attempt is missing its current question.");

        if (current.QuestionId != request.CurrentQuestionId ||
            attempt.NavigationVersion != request.ExpectedNavigationVersion)
            return Fail(409, nameof(request.ExpectedNavigationVersion),
                "The navigation position is outdated. Resume the saved attempt and retry.");

        long? destination = request.Action switch
        {
            NavigationAction.Next => (long)attempt.CurrentQuestionIndex + 1,
            NavigationAction.Previous => (long)attempt.CurrentQuestionIndex - 1,
            NavigationAction.Revisit => request.TargetQuestionNumber is { } number ? (long)number - 1 : null,
            _ => null
        };

        if (destination is null || destination < 0 ||
            !state.Positions.Any(q => q.OrderIndex == destination.Value))
            return Fail(400, nameof(request.TargetQuestionNumber),
                "The requested question is outside the saved attempt order.");

        // A revisit to the current question changes neither the position nor its revision.
        if (destination.Value == attempt.CurrentQuestionIndex)
            return RequestResponse.Ok();

        if (attempt.NavigationVersion == int.MaxValue)
            return Fail(409, nameof(request.ExpectedNavigationVersion), "The navigation revision cannot be advanced.");

        // Recheck the deadline immediately before changing the position.
        var now = DateTime.UtcNow;
        if (attempt.Deadline <= now)
            return Fail(409, NavigateQuestionCommand.ExpiredAttemptConflict, "The attempt deadline has passed.");

        attempt.CurrentQuestionIndex = (int)destination.Value;
        attempt.NavigationVersion++;
        attempt.UpdatedAt = now;

        return RequestResponse.Ok();
    }

    private static RequestResponse Fail(int status, string key, string message)
        => RequestResponse.Fail(status, new Dictionary<string, string[]> { [key] = [message] });
}
