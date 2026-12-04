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
            var Quiz = await quizRepo.GetByIdAsync(request.id, cancellationToken);

            if (Quiz is null || Quiz.IsDeleted)
            {
                return RequestResponse<bool>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "Quiz not found or has been deleted" }
                });
            }
            
            if(Quiz.Status == QuizStatus.Published)
            {
                return RequestResponse<bool>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "This quiz is published and cannot be deleted." }
                });
            }

            var hasInProgressAttempt = await quizRepo.GetAll().AnyAsync(quiz => quiz.Id == request.id && quiz.Attempts
            .Any(attempt =>!attempt.IsDeleted && attempt.Status == AttemptStatus.InProgress),cancellationToken);

            if (hasInProgressAttempt)
            {
                return RequestResponse<bool>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = ["This quiz has an in-progress attempt and cannot be deleted."]
                });
            }

            var QuizQuestions = await quizRepo.GetAll().AsTracking().Where(q => q.Id == request.id)
                .SelectMany(q => q.QuizQuestions)
                .Where(Question=> !Question.IsDeleted)
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;

            Quiz.IsDeleted = true;
            Quiz.DeletedAt = now;
            Quiz.UpdatedAt = now;

            foreach (var question in QuizQuestions)
            {
                question.IsDeleted = true;
                question.DeletedAt = now;
                question.UpdatedAt = now;
            }

            return RequestResponse<bool>.Ok(true);

        }
    }
}
