using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.SubmitAttempt.DTO;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public sealed class GetAttemptSubmissionSummaryQueryHandler
        : IRequestHandler<GetAttemptSubmissionSummaryQuery, RequestResponse<AttemptSubmissionSummaryDto>>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public GetAttemptSubmissionSummaryQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<AttemptSubmissionSummaryDto>> Handle(
            GetAttemptSubmissionSummaryQuery request,
            CancellationToken cancellationToken)
        {
            var attempt = await _attemptRepository
                .GetAll()
                .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
                .Select(a => new
                {
                    a.Id,
                    a.StudentId,
                    a.QuizId,
                    a.Status,
                    a.Score,
                    a.Passed,
                    a.PassScoreSnapshot,
                    a.SubmittedAt,
                    a.QuizEndDateSnapshot,
                    a.QuizDurationMinutesSnapshot,
                    TotalQuestions = a.Questions.Count,
                    AnsweredQuestions = a.Answers.Count(ans => ans.SelectedOptionId != null)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (attempt is null)
                return RequestResponse<AttemptSubmissionSummaryDto>.Fail(404, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "Attempt not found or deleted." } }
                });

            if (attempt.StudentId != request.StudentId)
                return RequestResponse<AttemptSubmissionSummaryDto>.Fail(403, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "You are not authorized to view this attempt." } }
                });

            if (attempt.Status == AttemptStatus.InProgress)
                return RequestResponse<AttemptSubmissionSummaryDto>.Fail(409, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "This attempt is still in progress." } }
                });

            var score = attempt.Score ?? 0m;

            var bestScore = await _attemptRepository
                .GetAll()
                .WithFinalizedScore()
                .Where(a => a.StudentId == request.StudentId && a.QuizId == attempt.QuizId)
                .MaxAsync(a => (decimal?)a.Score, cancellationToken) ?? score;

            var reviewReleaseAt = QuizAttempt.CalculateReviewReleaseAt(
                attempt.QuizEndDateSnapshot, attempt.QuizDurationMinutesSnapshot);

            var hasUnfinalizedAttempts = await _attemptRepository
                .GetAll()
                .InProgress()
                .AnyAsync(a => a.QuizId == attempt.QuizId,
                          cancellationToken);

            var isReviewAvailable = QuizAttempt.CanReleaseReview(
                attempt.Status, reviewReleaseAt, DateTime.UtcNow, hasUnfinalizedAttempts);

            var unansweredQuestions = Math.Max(0, attempt.TotalQuestions - attempt.AnsweredQuestions);

            var dto = new AttemptSubmissionSummaryDto(
                AttemptId: attempt.Id,
                Status: attempt.Status,
                Score: score,
                Passed: attempt.Passed ?? false,
                PassScoreSnapshot: attempt.PassScoreSnapshot,
                TotalQuestions: attempt.TotalQuestions,
                AnsweredQuestions: attempt.AnsweredQuestions,
                UnansweredQuestions: unansweredQuestions,
                SubmittedAt: attempt.SubmittedAt,
                BestScore: bestScore,
                ReviewReleaseAt: reviewReleaseAt,
                IsReviewAvailable: isReviewAvailable);

            return RequestResponse<AttemptSubmissionSummaryDto>.Ok(dto);
        }
    }
}
