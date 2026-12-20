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
            var offset = checked((int)(((long)request.PageNumber - 1) * request.PageSize));

            // All non-deleted attempts (used for quiz-wide review eligibility).
            var allAttempts = _repository.GetAll().AsNoTracking()
                .Where(a => !a.IsDeleted);

            // Current student's non-deleted attempts.
            var studentAttempts = allAttempts
                .Where(a => a.StudentId == request.StudentId);

            // Total count before pagination.
            var totalCount = await studentAttempts.CountAsync(cancellationToken);

            // Project only required fields for the requested page and compute BestScore & quiz-wide unfinalized status in DB.
            var page = await studentAttempts
                .OrderByDescending(a => a.StartTime)
                .ThenByDescending(a => a.Id)
                .Skip(offset)
                .Take(request.PageSize)
                .Select(a => new
                {
                    a.Id,
                    a.QuizId,
                    a.QuizTitleSnapshot,
                    DiplomaId = a.Quiz.DiplomaId,
                    DiplomaTitle = a.Quiz.Diploma.Title,
                    a.Status,
                    a.Deadline,
                    a.SubmittedAt,
                    a.Score,
                    a.Passed,
                    a.QuizEndDateSnapshot,
                    a.QuizDurationMinutesSnapshot,
                    BestScore = studentAttempts
                        .Where(b =>
                            b.QuizId == a.QuizId &&
                            b.Status != AttemptStatus.InProgress &&
                            b.Score.HasValue)
                        .Max(b => b.Score),
                    HasUnfinalizedAttempts = allAttempts
                        .Any(b =>
                            b.QuizId == a.QuizId &&
                            b.Status == AttemptStatus.InProgress)
                })
                .ToListAsync(cancellationToken);

            var nowUtc = DateTime.UtcNow;

            // Map projected rows to DTO.
            var items = page.Select(a =>
            {
                var isActive = a.Status == AttemptStatus.InProgress;
                var canResume = isActive && nowUtc < a.Deadline;

                DateTime? reviewReleaseAt =
                    a.QuizEndDateSnapshot.HasValue && a.QuizDurationMinutesSnapshot.HasValue
                        ? a.QuizEndDateSnapshot.Value.AddMinutes(a.QuizDurationMinutesSnapshot.Value)
                        : null;

                var canReview =
                    !isActive &&
                    reviewReleaseAt.HasValue &&
                    nowUtc >= reviewReleaseAt.Value &&
                    !a.HasUnfinalizedAttempts;

                return new AttemptHistoryDTO
                {
                    AttemptId = a.Id,
                    QuizId = a.QuizId,
                    QuizTitle = a.QuizTitleSnapshot,
                    DiplomaId = a.DiplomaId,
                    DiplomaTitle = a.DiplomaTitle,
                    SubmittedAt = isActive ? null : a.SubmittedAt,
                    Score = isActive ? null : a.Score,
                    Status = a.Status.ToString(),
                    Passed = isActive ? null : a.Passed,
                    BestScore = a.BestScore,
                    CanReview = canReview,
                    CanResume = canResume,
                    ReviewReleaseAt = reviewReleaseAt
                };
            }).ToList();

            // Create paginated result.
            var paginatedResult = new PaginatedResult<AttemptHistoryDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            // Return successful response.
            return RequestResponse<PaginatedResult<AttemptHistoryDTO>>.Ok(paginatedResult);
        }
    }
     
}
