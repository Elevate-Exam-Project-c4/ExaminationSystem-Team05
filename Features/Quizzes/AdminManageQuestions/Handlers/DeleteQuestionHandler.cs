using exam_system.Common.Exceptions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;
using exam_system.Persistence.DataAccess.Implementation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class DeleteQuestionHandler (IUnitOfWork unitOfWork): IRequestHandler<DeleteQuestion, RequestResponse>
    {
        public async Task<RequestResponse> Handle(DeleteQuestion request, CancellationToken cancellationToken)
        {
            var time = DateTime.UtcNow;
            var repo = unitOfWork.GetRepository<Question>();
            var question = await repo.GetByIdAsync(request.QuestionId);

            if (question is null || question.IsDeleted)
                throw new NotFoundException($"Question with ID {request.QuestionId} not found.");

            question.IsDeleted = true;
            question.DeletedAt = time;
            question.UpdatedAt = time;

            repo.Update(question);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse.Ok();
        }
    }
}