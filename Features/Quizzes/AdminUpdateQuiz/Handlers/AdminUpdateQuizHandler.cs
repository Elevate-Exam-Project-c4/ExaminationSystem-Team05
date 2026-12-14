using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Handlers;

public class AdminUpdateQuizHandler(
    IUnitOfWork unitOfWork,
    IGenericRepository<Quiz> quizRepo) : IRequestHandler<AdminUpdateQuizCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        AdminUpdateQuizCommand request,
        CancellationToken cancellationToken)
    {
        var data = request.AdminUpdateQuizDTO;

        var quiz = await quizRepo.GetByIdAsync(data.QuizId, cancellationToken);

        if (quiz is null || quiz.IsDeleted)
        {
            return RequestResponse<Guid>.Fail(
                StatusCodes.Status404NotFound,
                new Dictionary<string, string[]>
                {
                    { nameof(data.QuizId), ["Quiz not found or has been deleted."] }
                });
        }

        // Check if any attempt (any student, any status) has ever started for this quiz.
        var hasStartedAttempt = await quizRepo.GetAll()
            .AnyAsync(q => q.Id == data.QuizId && q.Attempts.Any(), cancellationToken);

        if (hasStartedAttempt)
        {
            var lockedSettingsChanged =
                quiz.StartDate != data.StartDate!.Value ||
                quiz.EndDate != data.EndDate!.Value ||
                quiz.DurationMinutes != data.DurationMinutes ||
                quiz.PassScore != data.PassScore ||
                quiz.MaxAttempts != data.MaximumAttempts;

            if (lockedSettingsChanged)
            {
                return RequestResponse<Guid>.Fail(
                    StatusCodes.Status409Conflict,
                    new Dictionary<string, string[]>
                    {
                        { nameof(data.QuizId), ["Assessment settings cannot be modified after the first attempt has started."] }
                    });
            }
        }
        else
        {
            quiz.StartDate = data.StartDate!.Value;
            quiz.EndDate = data.EndDate!.Value;
            quiz.DurationMinutes = data.DurationMinutes;
            quiz.PassScore = data.PassScore;
            quiz.MaxAttempts = data.MaximumAttempts;
        }

        quiz.Title = data.Title.Trim();
        quiz.Instructions = data.Instructions?.Trim();
        quiz.UpdatedAt = DateTime.UtcNow;

        quizRepo.Update(quiz);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<Guid>.Ok(quiz.Id, StatusCodes.Status200OK);
    }
}
