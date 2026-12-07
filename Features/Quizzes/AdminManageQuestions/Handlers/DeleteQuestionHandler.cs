using exam_system.Common.Exceptions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Extensions;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;
using exam_system.Persistence.DataAccess.Implementation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class DeleteQuestionHandler(IGenericRepository<Question> questionRepo, IUnitOfWork unitOfWork) : IRequestHandler<DeleteQuestion, RequestResponse>
    {
        public Task<RequestResponse> Handle(DeleteQuestion request, CancellationToken cancellationToken)
             => unitOfWork.ExecuteInTransactionAsync(async () =>
             {
                 var now = DateTime.UtcNow;
                 var repo = questionRepo;

                 var question = await repo.GetAll()
                     .AsTracking()
                     .Include(q => q.QuizQuestions.Where(qq => !qq.IsDeleted))
                     .Include(q => q.QuestionOptions.Where(qo => !qo.IsDeleted))
                     .FirstOrDefaultAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);

                 if (question is null)
                     return RequestResponse.Fail(404, new Dictionary<string, string[]>
                     {
                         ["QuestionId"] = new[] { $"Question with ID {request.QuestionId} not found." }
                     });

                 if (await repo.GetAll().IsLockedAsync(request.QuestionId, cancellationToken))
                     return RequestResponse.Fail(409, new Dictionary<string, string[]>
                     {
                         ["QuestionId"] = new[] { "Question is used in a published quiz or a quiz with attempts and cannot be deleted." }
                     });

                 foreach (var link in question.QuizQuestions)
                 {
                     link.IsDeleted = true;
                     link.DeletedAt = now;
                     link.UpdatedAt = now;
                 }

                 foreach (var option in question.QuestionOptions)
                 {
                     option.IsDeleted = true;
                     option.DeletedAt = now;
                     option.UpdatedAt = now;
                 }

                 question.IsDeleted = true;
                 question.DeletedAt = now;
                 question.UpdatedAt = now;

                 await unitOfWork.SaveChangesAsync(cancellationToken);
                 return RequestResponse.Ok();
             }, cancellationToken);
    }
}
