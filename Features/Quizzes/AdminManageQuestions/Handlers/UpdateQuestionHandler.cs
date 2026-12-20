using exam_system.Common.Exceptions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Extensions;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class UpdateQuestionHandler(IGenericRepository<Question> questionRepo)
        : IRequestHandler<UpdateQuestion, RequestResponse>
    {
        public async Task<RequestResponse> Handle(UpdateQuestion request, CancellationToken cancellationToken)
        {
            var question = await questionRepo.GetByIdAsync(request.QuestionId, cancellationToken);

            if (question is null || question.IsDeleted)
            {
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["QuestionId"] = new[] { $"Question with ID {request.QuestionId} not found." }
                });
            }

            question.Text = request.Text;
            question.Explanation = request.Explanation;
            question.UpdatedAt = DateTime.UtcNow;

            questionRepo.Update(question);

            return RequestResponse.Ok();
        }
    }
}