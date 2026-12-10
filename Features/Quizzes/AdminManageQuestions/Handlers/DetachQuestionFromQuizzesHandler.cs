using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class DetachQuestionFromQuizzesHandler(IGenericRepository<QuizQuestion> membershipRepository)
         : IRequestHandler<DetachQuestionFromQuizzes, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            DetachQuestionFromQuizzes request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var links = await membershipRepository.GetAll()
                .AsTracking()
                .Where(link => link.QuestionId == request.QuestionId && !link.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var link in links)
            {
                link.IsDeleted = true;
                link.DeletedAt = now;
                link.UpdatedAt = now;
            }

            return RequestResponse.Ok();
        }
    }
}
