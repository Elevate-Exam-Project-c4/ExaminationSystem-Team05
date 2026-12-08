using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers
{
    public class ValidateQuizQuestionsQueryHandler(IGenericRepository<Question> questionRepo)
        : IRequestHandler<ValidateQuizQuestionsQuery, RequestResponse>
    {
        public async Task<RequestResponse> Handle(ValidateQuizQuestionsQuery request, CancellationToken cancellationToken)
        {
            var existingCount = await questionRepo.GetAll()
                .Where(q => !q.IsDeleted && request.QuestionIds.Contains(q.Id))
                .CountAsync(cancellationToken);

            if (existingCount != request.QuestionIds.Count)
            {
                return RequestResponse.Fail(400, new Dictionary<string, string[]>
                {
                    [nameof(request.QuestionIds)] = ["One or more questions do not exist or have been deleted."]
                });
            }

            return RequestResponse.Ok();
        }
    }
}