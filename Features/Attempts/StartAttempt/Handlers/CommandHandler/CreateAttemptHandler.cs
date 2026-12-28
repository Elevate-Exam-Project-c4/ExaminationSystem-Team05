using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.CommandHandler
{
    public class CreateAttemptHandler(IGenericRepository<QuizAttempt> repo): IRequestHandler<CreateAttemptCommand, CreatedAttemptDto>
    {
        public async Task<CreatedAttemptDto> Handle(CreateAttemptCommand r, CancellationToken ct)
        {
            var attempt = new QuizAttempt
            {
                Id = Guid.NewGuid(),
                StudentId = r.StudentId,
                QuizId = r.Quiz.Id,
                Status = AttemptStatus.InProgress,
                StartTime = DateTime.Now,
                Deadline = DateTime.Now.AddMinutes(r.Quiz.DurationMinutes),
                CurrentQuestionIndex = 0,
                QuizTitleSnapshot = r.Quiz.Title,
                PassScoreSnapshot = r.Quiz.PassScore,
                QuizEndDateSnapshot = r.Quiz.EndDate,
                QuizDurationMinutesSnapshot = r.Quiz.DurationMinutes
            };

            var shuffled = r.Questions.OrderBy(_ => Random.Shared.Next()).ToList();
            for (var i = 0; i < shuffled.Count; i++)
            {
                var q = shuffled[i];
                var aq = new AttemptQuestion
                {
                    AttemptId = attempt.Id,
                    QuestionId = q.QuestionId,
                    Text = q.Text,
                    Explanation = q.Explanation,
                    OrderIndex = i
                };
                var opts = q.Options.OrderBy(_ => Random.Shared.Next()).ToList();
                for (var j = 0; j < opts.Count; j++)
                    aq.Options.Add(new AttemptQuestionOption
                    {
                        AttemptId = attempt.Id,
                        QuestionId = q.QuestionId,
                        OptionId = opts[j].OptionId,
                        Text = opts[j].Text,
                        IsCorrect = opts[j].IsCorrect,
                        OrderIndex = j
                    });
                attempt.Questions.Add(aq);
            }

            await repo.AddAsync(attempt, ct);
            return new CreatedAttemptDto(attempt.Id, attempt.Deadline);
        }
    }
}
