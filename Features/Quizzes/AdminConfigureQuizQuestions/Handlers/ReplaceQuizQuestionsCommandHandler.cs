using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers
{
    public class ReplaceQuizQuestionsCommandHandler(IGenericRepository<Quiz> repo, IUnitOfWork unitOfWork) :
        IRequestHandler<ReplaceQuizQuestionsCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(ReplaceQuizQuestionsCommand request, CancellationToken cancellationToken)
        {



            var quiz = await repo.GetAll()
                .AsTracking()
                .Include(q => q.QuizQuestions)
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted, cancellationToken);

            if (quiz is null)
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["QuizId"] = new[] { $"Quiz with ID {request.QuizId} not found." }
                });

            var hasAttempts = await repo.GetAll()
                .AnyAsync(q => q.Id == request.QuizId && q.Attempts.Any(), cancellationToken);



            if (quiz.Status != QuizStatus.Draft || hasAttempts)
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["QuizId"] = new[] { "Only a draft quiz with no previous attempts can be configured." }
                });

            var now = DateTime.UtcNow;
            // Release all active order-index slots without violating the non-negative check constraint.
            // The transaction pipeline commits only after the final membership is persisted.
            foreach (var link in quiz.QuizQuestions.Where(l => !l.IsDeleted))
            {
                link.IsDeleted = true;
                link.DeletedAt = now;
                link.UpdatedAt = now;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);


            foreach (var item in request.Questions)
            {
                var link = quiz.QuizQuestions.FirstOrDefault(z => z.QuestionId == item.QuestionId);

                if (link is null)
                {
                    quiz.QuizQuestions.Add(new QuizQuestion
                    {
                        QuizId = quiz.Id,
                        QuestionId = item.QuestionId,
                        OrderIndex = item.OrderIndex,
                        CreatedAt = now,
                        UpdatedAt = now,
                        IsDeleted = false
                    });
                }
                else
                {
                    link.OrderIndex = item.OrderIndex;
                    link.IsDeleted = false;
                    link.DeletedAt = null;
                    link.UpdatedAt = now;
                }
            }


            return RequestResponse.Ok();

        }
    }
}
