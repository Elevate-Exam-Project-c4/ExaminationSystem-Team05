using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class GetQuizUnpublishStateQueryHandler(IGenericRepository<Quiz> quizRepo)
    : IRequestHandler<GetQuizUnpublishStateQuery, RequestResponse<QuizUnpublishStateDto>>
{
    public async Task<RequestResponse<QuizUnpublishStateDto>> Handle(
        GetQuizUnpublishStateQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var state = await quizRepo.GetAll()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .Select(q => new QuizUnpublishStateDto(q.Status,
                q.Attempts.Where(a => !a.IsDeleted && a.Status == AttemptStatus.InProgress
                    && a.Deadline <= now)
                    .OrderBy(a => a.Deadline).ThenBy(a => a.Id)
                    .Select(a => a.Id).ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        return state is null
            ? RequestResponse<QuizUnpublishStateDto>.Fail(404, new Dictionary<string, string[]>
            {
                [nameof(request.QuizId)] = ["Quiz or diploma not found."]
            })
            : RequestResponse<QuizUnpublishStateDto>.Ok(state);
    }
}
