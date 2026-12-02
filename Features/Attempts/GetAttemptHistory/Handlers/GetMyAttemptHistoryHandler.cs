using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Attempts.GetAttemptHistory.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetAttemptHistory.Handlers
{
    public class GetMyAttemptHistoryHandler : IRequestHandler<GetMyAttemptHistoryQuery, RequestResponse<PaginatedResult<AttemptHistoryDTO>>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;

        public GetMyAttemptHistoryHandler(IGenericRepository<QuizAttempt> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<PaginatedResult<AttemptHistoryDTO>>> Handle(GetMyAttemptHistoryQuery request, CancellationToken cancellationToken)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);
            // Get student's attempts.
            var attemptsQuery = _repository.GetAll().AsNoTracking()
                .Where(a => a.StudentId == request.StudentId && !a.IsDeleted);
             
            // Total count before pagination.
            var totalCount = await attemptsQuery.CountAsync(cancellationToken);
            // Best score for each quiz.
            var bestScores = await attemptsQuery
               .Where(a =>
                   a.Status != AttemptStatus.InProgress &&
                   a.Score.HasValue)
               .GroupBy(a => a.QuizId)
               .Select(g => new
               {
                   QuizId = g.Key,
                   BestScore = g.Max(a => a.Score)
               })
               .ToDictionaryAsync(
                   x => x.QuizId,
                   x => x.BestScore,
                   cancellationToken);
            // Get current page.
            var attempts = await attemptsQuery
                   .OrderByDescending(a => a.StartTime)
                .ThenByDescending(a => a.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            // 5. Map attempts to DTO.
            var items = attempts.Select(a =>
            {
                bestScores.TryGetValue(a.QuizId, out var bestScore);

                var isActive =
                    a.Status == AttemptStatus.InProgress;

                return new AttemptHistoryDTO
                {
                    AttemptId = a.Id,
                    QuizId = a.QuizId,
                    QuizTitle = a.QuizTitleSnapshot,
                    SubmittedAt = isActive ? null : a.SubmittedAt,
                    Score = isActive ? null : a.Score,
                    Status = a.Status.ToString(),
                    Passed = isActive ? null : a.Passed,
                    BestScore = bestScore
                };
            }).ToList();
            // 7. Create paginated result.
            var paginatedResult = new PaginatedResult<AttemptHistoryDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            // 8. Return successful response.
            return RequestResponse<PaginatedResult<AttemptHistoryDTO>>.Ok(paginatedResult);
        }
    }
     
}
