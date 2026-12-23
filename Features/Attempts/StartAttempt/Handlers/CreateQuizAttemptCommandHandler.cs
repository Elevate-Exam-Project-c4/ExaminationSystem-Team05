using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

internal sealed class CreateQuizAttemptCommandHandler(IGenericRepository<QuizAttempt> attemptRepo)
    : IRequestHandler<CreateQuizAttemptCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        CreateQuizAttemptCommand request, CancellationToken cancellationToken)
    {
        var quiz = request.Quiz;
        var attempt = new QuizAttempt
        {
            Id = Guid.NewGuid(),
            StudentId = request.StudentId,
            QuizId = quiz.QuizId,
            Status = AttemptStatus.InProgress,
            StartTime = request.StartTime,
            Deadline = request.StartTime.AddMinutes(quiz.DurationMinutes),
            CurrentQuestionIndex = 0,
            NavigationVersion = 0,
            QuizTitleSnapshot = quiz.Title,
            PassScoreSnapshot = quiz.PassScore,
            QuizEndDateSnapshot = quiz.EndDate,
            QuizDurationMinutesSnapshot = quiz.DurationMinutes,
            CreatedAt = request.StartTime,
            UpdatedAt = request.StartTime
        };

        var questions = quiz.Questions.ToArray();
        Random.Shared.Shuffle(questions);

        for (var questionIndex = 0; questionIndex < questions.Length; questionIndex++)
        {
            var source = questions[questionIndex];
            var snapshot = new AttemptQuestion
            {
                AttemptId = attempt.Id,
                QuestionId = source.QuestionId,
                Text = source.Text,
                Explanation = source.Explanation,
                OrderIndex = questionIndex
            };

            var choices = source.Options.ToArray();
            Random.Shared.Shuffle(choices);

            for (var optionIndex = 0; optionIndex < choices.Length; optionIndex++)
            {
                var choice = choices[optionIndex];
                snapshot.Options.Add(new AttemptQuestionOption
                {
                    AttemptId = attempt.Id,
                    QuestionId = source.QuestionId,
                    OptionId = choice.OptionId,
                    Text = choice.Text,
                    IsCorrect = choice.IsCorrect,
                    OrderIndex = optionIndex
                });
            }

            attempt.Questions.Add(snapshot);
        }

        await attemptRepo.AddAsync(attempt, cancellationToken);
        return RequestResponse<Guid>.Ok(attempt.Id, 201);
    }
}
