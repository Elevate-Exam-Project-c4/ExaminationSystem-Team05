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
            var attempt = await _attemptRepository
                .GetAll()
                .AsTracking()
                .Include(a => a.Questions)
                    .ThenInclude(q => q.Options)
                .Include(a => a.Answers)
                .FirstOrDefaultAsync(a => a.Id == request.AttemptId && !a.IsDeleted, cancellationToken);
            if (attempt is null)
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "Attempt not found or deleted." } }
                });

            if (attempt.Status != AttemptStatus.InProgress)
                return RequestResponse.Ok();

            var correctOptions = attempt.Questions
                .SelectMany(q => q.Options)
                .Where(o => o.IsCorrect)
                .Select(o => (o.QuestionId, o.OptionId))
                .ToHashSet();
            foreach (var answer in attempt.Answers)
            {
                answer.IsCorrect = answer.SelectedOptionId.HasValue
                    && correctOptions.Contains((answer.QuestionId, answer.SelectedOptionId.Value));
            }

            var totalQuestions = attempt.Questions.Count;
            var correctAnswersCount = attempt.Answers.Count(a => a.IsCorrect == true);

            var score = totalQuestions == 0
                ? 0m
                : Math.Round((decimal)correctAnswersCount / totalQuestions * 100m, 2, MidpointRounding.AwayFromZero);

            attempt.Score = score;
            attempt.Passed = score >= attempt.PassScoreSnapshot;
            attempt.Status = request.FinalStatus;
            attempt.SubmittedAt = request.FinalStatus == AttemptStatus.TimedOut
                ? attempt.Deadline
                : DateTime.UtcNow;

            _attemptRepository.Update(attempt);

            return RequestResponse.Ok();
        }
    }
}
