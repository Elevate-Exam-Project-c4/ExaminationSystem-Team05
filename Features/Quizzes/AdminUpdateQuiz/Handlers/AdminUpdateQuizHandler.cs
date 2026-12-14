using exam_system.Common.Enums;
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
        var quiz = await quizRepo.GetAll()
            .AsTracking()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (quiz is null)
        {
            return RequestResponse<Guid>.Fail(
                StatusCodes.Status404NotFound,
                new Dictionary<string, string[]>
                {
                    { nameof(request.QuizId), ["Quiz not found or has been deleted."] }
                });
        }

        // Prevent rescheduling a previously published quiz whose entry window has already closed.
        var datesChanged =
            quiz.StartDate != request.StartDate!.Value ||
            quiz.EndDate != request.EndDate!.Value;

        if ((quiz.Status == QuizStatus.Published || quiz.PublishedAt.HasValue)
            && quiz.EndDate <= DateTime.UtcNow
            && datesChanged)
        {
            return RequestResponse<Guid>.Fail(
                StatusCodes.Status409Conflict,
                new Dictionary<string, string[]>
                {
                    { nameof(request.QuizId), ["A closed quiz cannot be rescheduled."] }
                });
        }

        // Check if any attempt (any student, any status) has ever started for this quiz.
        var hasStartedAttempt = await quizRepo.GetAll()
            .AnyAsync(q => q.Id == request.QuizId && q.Attempts.Any(), cancellationToken);

        if (hasStartedAttempt)
        {
            var lockedSettingsChanged =
                quiz.StartDate != request.StartDate!.Value ||
                quiz.EndDate != request.EndDate!.Value ||
                quiz.DurationMinutes != request.DurationMinutes ||
                quiz.PassScore != request.PassScore ||
                quiz.MaxAttempts != request.MaximumAttempts;

            if (lockedSettingsChanged)
            {
                return RequestResponse<Guid>.Fail(
                    StatusCodes.Status409Conflict,
                    new Dictionary<string, string[]>
                    {
                        { nameof(request.QuizId), ["Assessment settings cannot be modified after the first attempt has started."] }
                    });
            }
        }
        else
        {
            quiz.StartDate = request.StartDate!.Value;
            quiz.EndDate = request.EndDate!.Value;
            quiz.DurationMinutes = request.DurationMinutes;
            quiz.PassScore = request.PassScore;
            quiz.MaxAttempts = request.MaximumAttempts;
        }

        quiz.Title = request.Title.Trim();
        quiz.Instructions = request.Instructions?.Trim();
        quiz.UpdatedAt = DateTime.UtcNow;

        quizRepo.Update(quiz);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<Guid>.Ok(quiz.Id, StatusCodes.Status200OK);
    }
}
