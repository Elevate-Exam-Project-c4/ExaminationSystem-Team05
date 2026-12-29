using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.SubmitAttempt.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public sealed class FinalizeAttemptCommandHandler
          : IRequestHandler<FinalizeAttemptCommand, RequestResponse>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public FinalizeAttemptCommandHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse> Handle(
            FinalizeAttemptCommand request,
            CancellationToken cancellationToken)
        {
            var data = await _attemptRepository
                .GetAll()
                .AsTracking()
                .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
                .Select(a => new
                {
                    Attempt = a, // tracked row to update
                    TotalQuestions = a.Questions.Count,
                    CorrectOptions = a.Questions
                        .SelectMany(q => q.Options)
                        .Where(o => o.IsCorrect)
                        .Select(o => new { o.QuestionId, o.OptionId })
                        .ToList(),
                    Answers = a.Answers.ToList() // tracked rows to update
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (data is null)
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "Attempt not found or deleted." } }
                });

            var attempt = data.Attempt;

            if (attempt.Status != AttemptStatus.InProgress)
                return RequestResponse.Ok();

            // One authoritative time for the whole finalization.
            var nowUtc = DateTime.UtcNow;
            var expired = nowUtc >= attempt.Deadline;

            if (request.FinalStatus == AttemptStatus.TimedOut && !expired)
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "Attempt deadline has not been reached yet." } }
                });

            var correctOptions = data.CorrectOptions
                .Select(o => (o.QuestionId, o.OptionId))
                .ToHashSet();

            foreach (var answer in data.Answers)
            {
                answer.IsCorrect = answer.SelectedOptionId.HasValue
                    && correctOptions.Contains((answer.QuestionId, answer.SelectedOptionId.Value));
            }

            var correctAnswersCount = data.Answers.Count(a => a.IsCorrect == true);

            var score = data.TotalQuestions == 0
                ? 0m
                : Math.Round((decimal)correctAnswersCount / data.TotalQuestions * 100m, 2, MidpointRounding.AwayFromZero);

            attempt.Score = score;
            attempt.Passed = score >= attempt.PassScoreSnapshot;
            attempt.Status = expired ? AttemptStatus.TimedOut : AttemptStatus.Submitted;
            attempt.SubmittedAt = expired ? attempt.Deadline : nowUtc;

            _attemptRepository.Update(attempt);

            return RequestResponse.Ok();
        }
    }
}
