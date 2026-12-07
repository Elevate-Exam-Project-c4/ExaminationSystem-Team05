using exam_system.Common.Exceptions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Extensions;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class UpdateQuestionHandler(IGenericRepository<Question> questionRepo, IUnitOfWork unitOfWork) : IRequestHandler<UpdateQuestion,RequestResponse>
    {
        public async Task<RequestResponse> Handle(UpdateQuestion request, CancellationToken cancellationToken)
        {
            var repo= questionRepo;
            var question = await repo.GetByIdAsync(request.QuestionId, cancellationToken);

            if (question is null || question.IsDeleted)
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["QuestionId"] = new[] { $"Question with ID {request.QuestionId} not found." }
                });

            if (await repo.GetAll().IsLockedAsync(request.QuestionId, cancellationToken))
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["QuestionId"] = new[] { "Question is used in a published quiz or a quiz with attempts and cannot be modified." }
                });

            question.Text = request.Text;
            question.Explanation = request.Explanation;
            question.UpdatedAt = DateTime.UtcNow;

            repo.Update(question);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse.Ok();
        }
    }
}
