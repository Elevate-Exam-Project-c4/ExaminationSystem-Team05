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
    public class ReplaceQuizQuestionsCommandHandler(
        IGenericRepository<QuizQuestion> membershipRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<ReplaceQuizQuestionsCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            ReplaceQuizQuestionsCommand request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            
            var existingLinks = await membershipRepository.GetAll()
                .AsTracking()
                .Where(link => link.QuizId == request.QuizId)
                .ToListAsync(cancellationToken);

            foreach (var link in existingLinks.Where(l => !l.IsDeleted))
            {
                link.IsDeleted = true;
                link.DeletedAt = now;
                link.UpdatedAt = now;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

         
            foreach (var item in request.Questions)
            {
                var existing = existingLinks.FirstOrDefault(l => l.QuestionId == item.QuestionId);

                if (existing is not null)
                {
                    existing.OrderIndex = item.OrderIndex;
                    existing.IsDeleted = false;
                    existing.DeletedAt = null;
                    existing.UpdatedAt = now;
                }
                else
                {
                    await membershipRepository.AddAsync(new QuizQuestion
                    {
                        QuizId = request.QuizId,
                        QuestionId = item.QuestionId,
                        OrderIndex = item.OrderIndex,
                        CreatedAt = now,
                        UpdatedAt = now,
                        IsDeleted = false
                    }, cancellationToken);
                }
            }

            return RequestResponse.Ok();
        }
    }
}
