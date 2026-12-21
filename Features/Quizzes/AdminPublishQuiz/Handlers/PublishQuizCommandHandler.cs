using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

internal sealed class PublishQuizCommandHandler(IGenericRepository<Quiz> quizRepo)
    : IRequestHandler<PublishQuizCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        PublishQuizCommand request, CancellationToken cancellationToken)
    {
        var quiz = await quizRepo.GetAll().AsTracking()
            .SingleOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted
                && !q.Diploma.IsDeleted, cancellationToken);

        if (quiz is null)
            return RequestResponse<Guid>.Fail(404, new Dictionary<string, string[]>
            {
                [nameof(request.QuizId)] = ["Quiz or diploma not found."]
            });

        if (quiz.Status == QuizStatus.Published)
            return RequestResponse<Guid>.Ok(quiz.Id);

        var now = DateTime.UtcNow;
        quiz.Status = QuizStatus.Published;
        quiz.PublishedAt = now;
        quiz.UpdatedAt = now;

        return RequestResponse<Guid>.Ok(quiz.Id);
    }
}
