using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.GetAttemptResults.Dtos;
using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetAttemptResults.Handlers
{
    public class GetAttemptResultsQueryHandler(IGenericRepository<QuizAttempt> quizAttemptRepo) : IRequestHandler<GetAttemptResultsQuery, RequestResponse<AttemptResultDto>>
    {
        private readonly IGenericRepository<QuizAttempt> quizAttemptRepo = quizAttemptRepo;

        public async Task<RequestResponse<AttemptResultDto>> Handle(GetAttemptResultsQuery request, CancellationToken cancellationToken)
        {
            var attempts = quizAttemptRepo.GetAll().Where(a => !a.IsDeleted);
            var scoredAttempts = attempts.WithFinalizedScore();
            var openAttempts = attempts.InProgress();
            var attempt = await attempts
                .Where(qa => qa.Id == request.AttemptId)
                .Select(qa => new
                {
                    qa.Id,
                    qa.StudentId,
                    qa.Status,
                    qa.Score,
                    qa.Passed,
                    qa.SubmittedAt,
                    qa.QuizEndDateSnapshot,
                    qa.QuizDurationMinutesSnapshot,
                    BestScore = scoredAttempts
                        .Where(a => a.StudentId == qa.StudentId && a.QuizId == qa.QuizId)
                        .Max(a => a.Score),
                    HasUnfinalizedAttempts = openAttempts.Any(a => a.QuizId == qa.QuizId)
                })
                .FirstOrDefaultAsync(cancellationToken);
           
            if (attempt == null)
            {
                return RequestResponse<AttemptResultDto>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = new[] { "Attempt was not found" }
                });
            }
            if (attempt.StudentId !=request.StudentId)
            {
                return RequestResponse<AttemptResultDto>.Fail(403, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = new[] { "This attempt does not belong to this Student" }
                });
            }
            if(attempt.Status==AttemptStatus.InProgress)
            {
                return RequestResponse<AttemptResultDto>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = new[] { "Cannot view results for an in-progress attempt" }
                });
            }

            if (attempt.Score is null || attempt.Passed is null)
            {
                return RequestResponse<AttemptResultDto>.Fail(
                    500,
                    new Dictionary<string, string[]>
                    {
                        ["AttemptResult"] =
                            ["The finalized attempt is missing its score or pass/fail result."]
                    });
            }




            if (attempt.QuizEndDateSnapshot is null || attempt.QuizDurationMinutesSnapshot is null)
            {
                return RequestResponse<AttemptResultDto>.Fail(
                    500,
                    new Dictionary<string, string[]>
                    {
                        ["ReviewReleaseAt"] =
                            ["The attempt is missing its original quiz schedule."]
                    });
            }

            var reviewReleasedAt = QuizAttempt.CalculateReviewReleaseAt(
                attempt.QuizEndDateSnapshot, attempt.QuizDurationMinutesSnapshot);
            var isReviewAvailable = QuizAttempt.CanReleaseReview(
                attempt.Status, reviewReleasedAt, DateTime.UtcNow, attempt.HasUnfinalizedAttempts);

            var summary = new AttemptResultDto
            {
                AttemptId = attempt.Id,
                Status = attempt.Status.ToString(),
                Score = attempt.Score.Value,
                Passed = attempt.Passed.Value,
                SubmittedAt = attempt.SubmittedAt,
                BestScore = attempt.BestScore,
                IsReviewAvailable = isReviewAvailable,
                ReviewReleaseAt = reviewReleasedAt,
                Questions = null
            };

            if(!isReviewAvailable)
            {
                return RequestResponse<AttemptResultDto>.Ok(summary);
            };

            var questions = await quizAttemptRepo.GetAll()
                .Where(qa => qa.Id == request.AttemptId
                && qa.StudentId == request.StudentId && !qa.IsDeleted)
                .SelectMany(qa => qa.Questions
                .OrderBy(qa => qa.OrderIndex)
                .Select(q => new AttemptQuestionResultDto
                {
                    QuestionNumber = q.OrderIndex + 1,
                    QuestionText = q.Text,
                    Explanation = q.Explanation,
                    Options = q.Options
                    .OrderBy(o => o.OrderIndex)
                    .Select(o => new AttemptOptionResultDto
                    {
                        Text = o.Text,
                        OptionId = o.OptionId,
                        IsCorrect = o.IsCorrect

                    }).ToList(),

                    SelectedOptionId = qa.Answers
                    .Where(a => a.QuestionId == q.QuestionId)
                    .Select(a => a.SelectedOptionId).FirstOrDefault(),

                    IsCorrect = qa.Answers.Where(a => a.QuestionId == q.QuestionId)
                    .Select(a => a.SelectedOptionId != null && a.IsCorrect == true)
                    .FirstOrDefault(),
                    CorrectOptionId = q.Options.Where(o => o.IsCorrect)
                    .Select(o => (Guid?)o.OptionId).FirstOrDefault()
                })).ToListAsync(cancellationToken);

            summary.Questions = questions;
            return RequestResponse<AttemptResultDto>.Ok(summary);
        }
    }
}
