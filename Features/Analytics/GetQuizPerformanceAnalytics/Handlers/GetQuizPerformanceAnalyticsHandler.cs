using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.DTOs;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Handlers;

public class GetQuizPerformanceAnalyticsHandler(
    IGenericRepository<QuizAttempt> repository,
    IMemoryCache cache)
    : IRequestHandler<GetQuizPerformanceAnalyticsQuery, RequestResponse<QuizPerformanceAnalyticsDto>>
{
    private readonly IGenericRepository<QuizAttempt> _repository = repository;
    private readonly IMemoryCache _cache = cache;

    public async Task<RequestResponse<QuizPerformanceAnalyticsDto>> Handle(
        GetQuizPerformanceAnalyticsQuery request,
        CancellationToken cancellationToken)
    {
        var diplomaKey = request.DiplomaId?.ToString("D") ?? "all";
        var startKey = request.StartDate?.ToString("O") ?? "none";
        var endKey = request.EndDate?.ToString("O") ?? "none";
        var cacheKey = $"quiz-performance:{diplomaKey}:{startKey}:{endKey}";

        if (_cache.TryGetValue<QuizPerformanceAnalyticsDto>(cacheKey, out var cachedResult) &&
            cachedResult is not null)
        {
            return RequestResponse<QuizPerformanceAnalyticsDto>.Ok(cachedResult);
        }

        // Only finalized (non-InProgress, non-deleted) attempts contribute to analytics.
        var finalizedAttempts = _repository.GetAll()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.Status != AttemptStatus.InProgress);

        if (request.DiplomaId.HasValue)
        {
            var diplomaId = request.DiplomaId.Value;
            finalizedAttempts = finalizedAttempts.Where(a => a.Quiz.DiplomaId == diplomaId);
        }

        // Effective completion time is SubmittedAt when present, falling back to Deadline (e.g., TimedOut attempts).
        if (request.StartDate.HasValue)
        {
            var startDate = request.StartDate.Value;
            finalizedAttempts = finalizedAttempts.Where(a => (a.SubmittedAt ?? a.Deadline) >= startDate);
        }

        if (request.EndDate.HasValue)
        {
            var endDate = request.EndDate.Value;
            finalizedAttempts = finalizedAttempts.Where(a => (a.SubmittedAt ?? a.Deadline) < endDate);
        }

        var quizStats = await finalizedAttempts
            .GroupBy(a => new
            {
                a.QuizId,
                QuizTitle = a.Quiz.Title
            })
            .Select(g => new
            {
                g.Key.QuizId,
                g.Key.QuizTitle,
                TotalAttempts = g.Count(),
                PassedAttempts = g.Count(a => a.Passed == true)
            })
            .OrderBy(x => x.QuizTitle)
            .ThenBy(x => x.QuizId)
            .ToListAsync(cancellationToken);

        var quizPerformance = quizStats
            .Select(x =>
            {
                var failedAttempts = x.TotalAttempts - x.PassedAttempts;
                var passRate = x.TotalAttempts > 0
                    ? Math.Round((decimal)x.PassedAttempts / x.TotalAttempts * 100m, 2)
                    : 0m;

                return new QuizPerformanceItemDto
                {
                    QuizId = x.QuizId,
                    QuizTitle = x.QuizTitle,
                    TotalAttempts = x.TotalAttempts,
                    PassedAttempts = x.PassedAttempts,
                    FailedAttempts = failedAttempts,
                    PassRate = passRate
                };
            })
            .ToList();

        // Aggregate from persisted AttemptQuestions and AttemptAnswers to preserve historical attempt content
        // and count unanswered appearances as incorrect across all shared quizzes.
        var weakQuestionStats = await finalizedAttempts
            .SelectMany(a => a.Questions, (a, q) => new
            {
                q.QuestionId,
                q.Text,
                IsCorrect = a.Answers.Any(ans => ans.QuestionId == q.QuestionId && ans.IsCorrect == true)
            })
            .GroupBy(x => x.QuestionId)
            .Select(g => new
            {
                QuestionId = g.Key,
                QuestionText = g.Max(x => x.Text) ?? string.Empty,
                TotalAppearances = g.Count(),
                CorrectResponses = g.Count(x => x.IsCorrect)
            })
            .Where(x => x.TotalAppearances > 0 && x.CorrectResponses * 100m < 40m * x.TotalAppearances)
            .OrderBy(x => (decimal)x.CorrectResponses / x.TotalAppearances)
            .ThenBy(x => x.QuestionId)
            .ToListAsync(cancellationToken);

        var weakQuestions = weakQuestionStats
            .Select(x =>
            {
                var incorrectResponses = x.TotalAppearances - x.CorrectResponses;
                var correctRate = Math.Round((decimal)x.CorrectResponses / x.TotalAppearances * 100m, 2);

                return new WeakQuestionDto
                {
                    QuestionId = x.QuestionId,
                    QuestionText = x.QuestionText,
                    TotalAppearances = x.TotalAppearances,
                    CorrectResponses = x.CorrectResponses,
                    IncorrectResponses = incorrectResponses,
                    CorrectRate = correctRate
                };
            })
            .ToList();

        var result = new QuizPerformanceAnalyticsDto
        {
            QuizPerformance = quizPerformance,
            WeakQuestions = weakQuestions
        };

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));

        return RequestResponse<QuizPerformanceAnalyticsDto>.Ok(result);
    }
}
