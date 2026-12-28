using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.QueryHandler
{
    public class GetQuizStartHandler(IGenericRepository<Quiz> repo)
    : IRequestHandler<GetQuizStartQuery, QuizStartDto?>
    {
        public async Task<QuizStartDto?> Handle(GetQuizStartQuery r, CancellationToken ct) =>
             await repo.GetAll()
                .Where(q => q.Id == r.QuizId && !q.IsDeleted && q.Status == QuizStatus.Published)
                .Select(q => new QuizStartDto(q.Id, q.DiplomaId, q.Title, q.StartDate,
                    q.EndDate, q.DurationMinutes, q.PassScore, q.MaxAttempts))
                .FirstOrDefaultAsync(ct);
    }
}
