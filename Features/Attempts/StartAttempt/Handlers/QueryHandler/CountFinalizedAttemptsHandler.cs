using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.QueryHandler
{
    public class CountFinalizedAttemptsHandler(IGenericRepository<QuizAttempt> repo): IRequestHandler<CountFinalizedAttemptsQuery, int>
    {
        public async Task<int> Handle(CountFinalizedAttemptsQuery r, CancellationToken ct) =>
            await repo.GetAll().CountAsync(a => a.StudentId == r.StudentId && a.QuizId == r.QuizId
                && !a.IsDeleted && a.Status != AttemptStatus.InProgress, ct);
    }
}
