using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class DetachQuestionOptionsHandler(IGenericRepository<Question> questionRepo)
         : IRequestHandler<DetachQuestionOptions, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            DetachQuestionOptions request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            // QuestionOption is not a BaseEntity, so it has no generic repository.
            // Same navigation-based tracked read used by the EXAM-29 handler (no Include).
            var options = await questionRepo.GetAll()
                .AsTracking()
                .Where(q => q.Id == request.QuestionId)
                .SelectMany(q => q.QuestionOptions)
                .Where(o => !o.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var option in options)
            {
                option.IsDeleted = true;
                option.DeletedAt = now;
                option.UpdatedAt = now;
            }

            return RequestResponse.Ok();
        }
    }
}
