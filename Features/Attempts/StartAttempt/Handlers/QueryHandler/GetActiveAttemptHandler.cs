using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.QueryHandler
{
    public class GetActiveAttemptHandler(IGenericRepository<QuizAttempt> repo): IRequestHandler<GetActiveAttemptQuery, ActiveAttemptDto?>
    {
        public async Task<ActiveAttemptDto?> Handle(GetActiveAttemptQuery r, CancellationToken ct) =>
            await repo.GetAll()
                .Where(a => a.StudentId == r.StudentId && !a.IsDeleted
                         && a.Status == AttemptStatus.InProgress && a.Deadline > r.Now)
                .Select(a => new ActiveAttemptDto(a.Id, a.QuizId))
                .FirstOrDefaultAsync(ct);
    }
}
