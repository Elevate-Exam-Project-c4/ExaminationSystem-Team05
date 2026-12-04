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
    public class ConfigureQuizQuestionsCommandHandler(IUnitOfWork unitOfWork) :
        IRequestHandler<ConfigureQuizQuestionsCommand, RequestResponse<ConfigureQuizQuestionsResponseDto>>
    {
        public async Task<RequestResponse<ConfigureQuizQuestionsResponseDto>> Handle(ConfigureQuizQuestionsCommand request, CancellationToken cancellationToken)
        {
            var repo = unitOfWork.GetRepository<Quiz>();


            var quiz = await repo.GetAll()
                .AsTracking()
                .Include(q => q.QuizQuestions)
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted, cancellationToken);

            if (quiz is null)
                return RequestResponse<ConfigureQuizQuestionsResponseDto>.Fail(404, new Dictionary<string, string[]>
                {
                    ["QuizId"] = new[] { $"Quiz with ID {request.QuizId} not found." }
                });

            var hasAttempts = await repo.GetAll()
                .AnyAsync(q => q.Id == request.QuizId && q.Attempts.Any(), cancellationToken);



            if (quiz.Status != QuizStatus.Draft || hasAttempts)
                return RequestResponse<ConfigureQuizQuestionsResponseDto>.Fail(409, new Dictionary<string, string[]>
                {
                    ["QuizId"] = new[] { "Only a draft quiz with no previous attempts can be configured." }
                });

            var requestedIds = request.Questions.Select(q => q.QuestionId).ToList();

            var existingQuestionIds = await unitOfWork.GetRepository<Question>().GetAll()
                .Where(q => requestedIds.Contains(q.Id) && !q.IsDeleted)
                .Select(q => q.Id)
                .ToListAsync(cancellationToken);

            var invalidIds = requestedIds.Except(existingQuestionIds).ToList();

            if (invalidIds.Count > 0)
                return RequestResponse<ConfigureQuizQuestionsResponseDto>.Fail(400, new Dictionary<string, string[]>
                {
                    ["Questions"] = new[] { $"Questions not found or deleted: {string.Join(", ", invalidIds)}" }
                });

            var now = DateTime.UtcNow;
            var requestedSet = requestedIds.ToHashSet();

            var tempIndex = -1;
            foreach (var link in quiz.QuizQuestions.Where(l => !l.IsDeleted))
            {
                if (!requestedSet.Contains(link.QuestionId))
                {
                    link.IsDeleted = true;
                    link.DeletedAt = now;
                    link.UpdatedAt = now;
                }
                else
                {
                    link.OrderIndex = tempIndex--;
                    link.UpdatedAt = now;
                }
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


            return RequestResponse<ConfigureQuizQuestionsResponseDto>.Ok(new ConfigureQuizQuestionsResponseDto
            {
                QuizId = quiz.Id,
                ConfiguredQuestionsCount = request.Questions.Count,
                Questions = request.Questions.OrderBy(i => i.OrderIndex).ToList()
            });

        }
    }
}
