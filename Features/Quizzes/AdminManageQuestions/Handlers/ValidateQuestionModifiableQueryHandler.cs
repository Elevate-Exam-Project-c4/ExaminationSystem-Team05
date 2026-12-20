using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Extensions;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using Microsoft.EntityFrameworkCore;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class ValidateQuestionModifiableQueryHandler(IGenericRepository<Question> questionRepo)
        : IRequestHandler<ValidateQuestionModifiableQuery, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            ValidateQuestionModifiableQuery request, CancellationToken cancellationToken)
        {
            var exists = await questionRepo.GetAll()
                .AnyAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);

            if (!exists)
            {
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["QuestionId"] = new[] { $"Question with ID {request.QuestionId} not found." }
                });
            }

            if (await questionRepo.GetAll().IsLockedAsync(request.QuestionId, cancellationToken))
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["QuestionId"] = new[]
                    {
                        $"Question is used in a published quiz or a quiz with attempts and cannot be {request.Operation}."
                    }
                });
            }

            return RequestResponse.Ok();
        }
    }
}
