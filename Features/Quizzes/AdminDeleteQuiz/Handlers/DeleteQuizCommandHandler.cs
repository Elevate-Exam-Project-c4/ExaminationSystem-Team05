using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Handlers
{
    public class DeleteQuizCommandHandler(IGenericRepository<Quiz> quizRepo) : IRequestHandler<DeleteQuizCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Quiz> quizRepo = quizRepo;

        public async Task<RequestResponse<bool>> Handle(DeleteQuizCommand request, CancellationToken cancellationToken)
        {
            var quiz = await quizRepo.GetByIdAsync(request.Id, cancellationToken);

            if (quiz is null || quiz.IsDeleted)
            {
                return RequestResponse<bool>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.Id)] = new[] { "Quiz not found or has been deleted" }
                });
            }
            
            if(quiz.Status == QuizStatus.Published)
            {
                return RequestResponse<bool>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.Id)] = new[] { "This quiz is published and cannot be deleted." }
                });
            }

            var hasInProgressAttempt = await quizRepo.GetAll().AnyAsync(q => q.Id == request.Id && q.Attempts
            .Any(attempt =>!attempt.IsDeleted && attempt.Status == AttemptStatus.InProgress),cancellationToken);

            if (hasInProgressAttempt)
            {
                return RequestResponse<bool>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.Id)] = ["This quiz has an in-progress attempt and cannot be deleted."]
                });
            }

            var quizQuestions = await quizRepo.GetAll().AsTracking().Where(q => q.Id == request.Id)
                .SelectMany(q => q.QuizQuestions)
                .Where(link => !link.IsDeleted)
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;

            quiz.IsDeleted = true;
            quiz.DeletedAt = now;
            quiz.UpdatedAt = now;

            foreach (var question in quizQuestions)
            {
                question.IsDeleted = true;
                question.DeletedAt = now;
                question.UpdatedAt = now;
            }

            return RequestResponse<bool>.Ok(true);

        }
    }
}
