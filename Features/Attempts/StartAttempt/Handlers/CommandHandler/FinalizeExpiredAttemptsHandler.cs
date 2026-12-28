using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.CommandHandler;

//Expired Attempt and Grade
public class FinalizeExpiredAttemptsHandler(
    IGenericRepository<QuizAttempt> attempts, IGenericRepository<AttemptAnswer> answers): IRequestHandler<FinalizeExpiredAttemptsCommand>
{
    public async Task<Unit> Handle(FinalizeExpiredAttemptsCommand r, CancellationToken ct)
    {
        var expiredAttempts = await attempts.GetAll()
            .Where(a => !a.IsDeleted && a.Status == AttemptStatus.InProgress && a.Deadline <= DateTime.UtcNow && (r.StudentId == null || a.StudentId == r.StudentId))
            .Select(a => new
            {
                a.Id,
                Total = a.Questions.Count,
                Answers = a.Answers.Select(x => new
                {
                    x.Id,
                    IsCorrect = a.Questions.Any(q => q.QuestionId == x.QuestionId&& q.Options.Any(o => o.OptionId == x.SelectedOptionId && o.IsCorrect))
                })
               .ToList()
            })
            .ToListAsync(ct);

        foreach (var expiredAttempt in expiredAttempts)
        {
            var attempt = await attempts.GetByIdAsync(expiredAttempt.Id, ct);
            if (attempt is null || attempt.Status != AttemptStatus.InProgress) continue;

            foreach (var graded in expiredAttempt.Answers)
            {
                var answer = await answers.GetByIdAsync(graded.Id, ct);
                answer?.IsCorrect = graded.IsCorrect;
            }

            var correct = expiredAttempt.Answers.Count(x => x.IsCorrect);
            attempt.Score = expiredAttempt.Total == 0 ? 0 : Math.Round(correct * 100m / expiredAttempt.Total, 2);
            attempt.Passed = attempt.Score >= attempt.PassScoreSnapshot;
            attempt.Status = AttemptStatus.TimedOut;
            attempt.SubmittedAt = attempt.Deadline;
        }
        return Unit.Value;
    }
}
