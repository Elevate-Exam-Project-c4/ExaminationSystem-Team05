using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminPublishQuiz.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class GetQuizPublicationStateQueryHandler(IGenericRepository<Quiz> quizRepo)
    : IRequestHandler<GetQuizPublicationStateQuery, RequestResponse<QuizStatus>>
{
    public async Task<RequestResponse<QuizStatus>> Handle(
        GetQuizPublicationStateQuery request, CancellationToken cancellationToken)
    {
        var status = await quizRepo.GetAll()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .Select(q => (QuizStatus?)q.Status)
            .SingleOrDefaultAsync(cancellationToken);

        return status.HasValue
            ? RequestResponse<QuizStatus>.Ok(status.Value)
            : RequestResponse<QuizStatus>.Fail(404, new Dictionary<string, string[]>
            {
                [nameof(request.QuizId)] = ["Quiz or diploma not found."]
            });
    }
}
