using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Attempts.GetAttemptResults.Dtos;
using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Shared;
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
            var QuizAttempt = await quizAttemptRepo.GetAll()
                .Where(qa => qa.Id == request.AttemptId
                 && !qa.IsDeleted).FirstOrDefaultAsync(cancellationToken);
           
            if (QuizAttempt == null)
            {
                return RequestResponse<AttemptResultDto>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = new[] { "Attempt was not found" }
                });
            }
            if (QuizAttempt.StudentId !=request.StudentId)
            {
                return RequestResponse<AttemptResultDto>.Fail(403, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = new[] { "This attempt does not belong to this Student" }
                });
            }
            if(QuizAttempt.Status==AttemptStatus.InProgress)
            {
                return RequestResponse<AttemptResultDto>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = new[] { "Cannot view results for an in-progress attempt" }
                });
            }

            if (QuizAttempt.Score is null || QuizAttempt.Passed is null)
            {
                return RequestResponse<AttemptResultDto>.Fail(
                    500,
                    new Dictionary<string, string[]>
                    {
                        ["AttemptResult"] =
                            ["The finalized attempt is missing its score or pass/fail result."]
                    });
            }




            if (QuizAttempt.QuizEndDateSnapshot is null || QuizAttempt.QuizDurationMinutesSnapshot is null)
            {
                return RequestResponse<AttemptResultDto>.Fail(
                    500,
                    new Dictionary<string, string[]>
                    {
                        ["ReviewReleaseAt"] =
                            ["The attempt is missing its original quiz schedule."]
                    });
            }

            var reviewReleasedAt = QuizAttempt.QuizEndDateSnapshot.Value
                .AddMinutes(QuizAttempt.QuizDurationMinutesSnapshot.Value);

            var now = DateTime.UtcNow;
            var releaseTimeReached = now >= reviewReleasedAt;


            var hasUnfinalizedAttempts = await quizAttemptRepo.GetAll().AnyAsync(qa => qa.QuizId == QuizAttempt.QuizId
            && !qa.IsDeleted && qa.Status == AttemptStatus.InProgress,cancellationToken);

            var isReviewAvailable = releaseTimeReached && !hasUnfinalizedAttempts;

            var BestScore = await quizAttemptRepo.GetAll()
                .Where(qa => qa.StudentId == request.StudentId
                && qa.QuizId == QuizAttempt.QuizId
                && !qa.IsDeleted && qa.Status != AttemptStatus.InProgress
                && qa.Score.HasValue).MaxAsync(qa => qa.Score, cancellationToken);

            var Summary = new AttemptResultDto
            {
                AttemptId = QuizAttempt.Id,
                Status = QuizAttempt.Status.ToString(),
                Score = QuizAttempt.Score.Value,
                Passed = QuizAttempt.Passed.Value,
                SubmittedAt = QuizAttempt.SubmittedAt,
                BestScore = BestScore,
                IsReviewAvailable = isReviewAvailable,
                ReviewReleaseAt = reviewReleasedAt,
                Questions = null
            };

            if(!isReviewAvailable)
            {
                return RequestResponse<AttemptResultDto>.Ok(Summary);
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

            var detailedResult = new AttemptResultDto
            {
                AttemptId = QuizAttempt.Id,
                Status = QuizAttempt.Status.ToString(),
                Score = QuizAttempt.Score.Value,
                Passed = QuizAttempt.Passed.Value,
                SubmittedAt = QuizAttempt.SubmittedAt,
                BestScore = BestScore,
                IsReviewAvailable = isReviewAvailable,
                ReviewReleaseAt = reviewReleasedAt,
                Questions = questions
            };

            return RequestResponse<AttemptResultDto>.Ok(detailedResult);
        }
    }
}
