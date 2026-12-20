using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.DTOs;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Handlers
{
    public class GetStudentPerformanceAnalyticsHandler : IRequestHandler<GetStudentPerformanceAnalyticsQuery, RequestResponse<StudentPerformanceAnalyticsDto>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;
        private readonly IMemoryCache _cache;

        public GetStudentPerformanceAnalyticsHandler(
            IGenericRepository<QuizAttempt> repository,
            IMemoryCache cache)
        {
            _repository = repository;
            _cache = cache;
        }
        public async Task<RequestResponse<StudentPerformanceAnalyticsDto>> Handle(GetStudentPerformanceAnalyticsQuery request, CancellationToken cancellationToken)
        {
            // 1.Validate the requested date range.
            if(request.StartDate.HasValue != request.EndDate.HasValue)
            {
                return RequestResponse<StudentPerformanceAnalyticsDto>.Fail(
                 400,
                 new Dictionary<string, string[]>
                 {
                        {
                            "DateRange",
                            new[] { "Both StartDateUtc and EndDateUtc must be provided." }
                        }
                 });
            }
            if (request.StartDate.HasValue &&
            request.StartDate.Value >= request.EndDate!.Value)
            {
                return RequestResponse<StudentPerformanceAnalyticsDto>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        {
                            "DateRange",
                            new[] { "StartDateUtc must be earlier than EndDateUtc." }
                        }
                    });
            }
            // The requested range is half-open [start, end). Bound the number of daily buckets.
            const int maxReportDays = 366;
            if (request.StartDate.HasValue)
            {
                var firstDay = DateOnly.FromDateTime(request.StartDate.Value);
                var lastDay = DateOnly.FromDateTime(request.EndDate!.Value.AddTicks(-1));
                var bucketCount = lastDay.DayNumber - firstDay.DayNumber + 1;
                if (bucketCount > maxReportDays)
                {
                    return RequestResponse<StudentPerformanceAnalyticsDto>.Fail(
                        400, new Dictionary<string, string[]>
                        {
                            ["DateRange"] = new[] { "The requested date range must not exceed 366 UTC calendar days." }
                        });
                }
            }

            // 2. Check in-memory cache before executing aggregation queries.
            var diplomaKey = request.DiplomaId?.ToString("D") ?? "all";
            var startKey = request.StartDate?.ToString("O") ?? "none";
            var endKey = request.EndDate?.ToString("O") ?? "none";
            var cacheKey = $"student-performance:{diplomaKey}:{startKey}:{endKey}";

            if (_cache.TryGetValue<StudentPerformanceAnalyticsDto>(cacheKey, out var cachedResult) &&
                cachedResult is not null)
            {
                return RequestResponse<StudentPerformanceAnalyticsDto>.Ok(cachedResult);
            }

            // 3. Access Attempt entity using the injected repository.
            var attempts = _repository.GetAll().AsNoTracking().Where(a => !a.IsDeleted);
            // Apply Diploma filter
            if (request.DiplomaId.HasValue)
            {
                attempts = attempts.Where(
                    a => a.Quiz.DiplomaId == request.DiplomaId.Value);
            }
            // 1. Average Scores By Diploma
            var finalizedAttempts = attempts
              .Where(a =>
                  a.Status != AttemptStatus.InProgress &&
                  a.Score.HasValue &&
                  a.SubmittedAt.HasValue);
            if (request.StartDate.HasValue)
            {
                var startDate = request.StartDate.Value;
                var endDate = request.EndDate!.Value;

                finalizedAttempts = finalizedAttempts.Where(a =>
                    a.SubmittedAt >= startDate &&
                    a.SubmittedAt < endDate);
            }
            var averageScores = await finalizedAttempts
             .GroupBy(a => new
             {
                 a.Quiz.DiplomaId,
                 DiplomaName = a.Quiz.Diploma.Title
             })
             .Select(g => new DiplomaAverageScoreDto
             {
                 DiplomaId = g.Key.DiplomaId,

                 DiplomaName = g.Key.DiplomaName,

                 AverageScore = g.Average(
                     a => (double)a.Score!.Value),

                 FinalizedAttemptsCount = g.Count()
             })
             .OrderBy(x => x.DiplomaName)
             .ToListAsync(cancellationToken);
            // ==========================================
            // 2. Daily Attempt Counts
            // ==========================================

            var dailyAttempts = attempts;

            if (request.StartDate.HasValue)
            {
                var startDate = request.StartDate.Value;
                var endDate = request.EndDate!.Value;

                dailyAttempts = dailyAttempts.Where(a =>
                    a.StartTime >= startDate &&
                    a.StartTime < endDate);
            }

            var dailyCounts = await dailyAttempts
                .GroupBy(a => a.StartTime.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    AttemptCount = g.Count()
                })
                .ToDictionaryAsync(
                    x => x.Date,
                    x => x.AttemptCount,
                    cancellationToken);
            // ==========================================
            // 3. Fill Missing Dates With Zero
            // ==========================================

            var dailyAttemptCounts = new List<DailyAttemptCountDto>();

            if (request.StartDate.HasValue)
            {
                var firstDay = DateOnly.FromDateTime(request.StartDate.Value);
                var lastDay = DateOnly.FromDateTime(request.EndDate!.Value.AddTicks(-1));

                for (var dayNumber = firstDay.DayNumber; dayNumber <= lastDay.DayNumber; dayNumber++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var day = DateOnly.FromDayNumber(dayNumber);
                    dailyCounts.TryGetValue(day.ToDateTime(TimeOnly.MinValue), out var attemptCount);

                    dailyAttemptCounts.Add(new DailyAttemptCountDto
                    {
                        Date = day,
                        AttemptCount = attemptCount
                    });
                }
            }
            else
            {
                dailyAttemptCounts = dailyCounts
                    .OrderBy(x => x.Key)
                    .Select(x => new DailyAttemptCountDto
                    {
                        Date = DateOnly.FromDateTime(x.Key),
                        AttemptCount = x.Value
                    })
                    .ToList();
            }

            // ==========================================
            // 4. Build Analytics Response
            // ==========================================

            var result = new StudentPerformanceAnalyticsDto
            {
                AverageScoresByDiploma = averageScores,

                DailyAttemptCounts = dailyAttemptCounts
            };

            _cache.Set(
                cacheKey,
                result,
                TimeSpan.FromMinutes(10));

            return RequestResponse<StudentPerformanceAnalyticsDto>.Ok(result);

        }
    }
}
