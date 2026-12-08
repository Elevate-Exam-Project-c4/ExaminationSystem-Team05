using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers
{
    public class ConfigureQuizQuestionsCommandHandler(
        IGenericRepository<Quiz> quizRepo,
        IUnitOfWork unitOfWork)
        : IRequestHandler<ConfigureQuizQuestionsCommand, RequestResponse<Guid>>
    {
        public async Task<RequestResponse<Guid>> Handle(
            ConfigureQuizQuestionsCommand request, CancellationToken cancellationToken)
        {
            var quiz = await quizRepo.GetAll()
                .AsTracking()
                .Include(q => q.QuizQuestions)
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted, cancellationToken);

            if (quiz is null)
            {
                return RequestResponse<Guid>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.QuizId)] = [$"Quiz with ID {request.QuizId} not found."]
                });
            }

            var hasAttempts = await quizRepo.GetAll()
                .AnyAsync(q => q.Id == request.QuizId && q.Attempts.Any(), cancellationToken);

            if (quiz.Status != QuizStatus.Draft || hasAttempts)
            {
                return RequestResponse<Guid>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.QuizId)] = ["Only a draft quiz with no previous attempts can be configured."]
                });
            }

            var now = DateTime.UtcNow;
            var requestedIds = request.Questions.Select(i => i.QuestionId).ToHashSet();

            
            var tempIndex = Math.Max(
                quiz.QuizQuestions.Select(l => l.OrderIndex).DefaultIfEmpty(0).Max(),
                request.Questions.Select(i => i.OrderIndex).DefaultIfEmpty(0).Max()) + 1;

            foreach (var link in quiz.QuizQuestions.Where(l => !l.IsDeleted))
            {
                if (!requestedIds.Contains(link.QuestionId))
                {
                    link.IsDeleted = true;
                    link.DeletedAt = now;
                }
                else
                {
                    link.OrderIndex = tempIndex++;
                }
                link.UpdatedAt = now;
            }
            await unitOfWork.SaveChangesAsync(cancellationToken);


            foreach (var item in request.Questions)
            {
                var link = quiz.QuizQuestions.FirstOrDefault(l => l.QuestionId == item.QuestionId);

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

            return RequestResponse<Guid>.Ok(quiz.Id);
        }
    }
}