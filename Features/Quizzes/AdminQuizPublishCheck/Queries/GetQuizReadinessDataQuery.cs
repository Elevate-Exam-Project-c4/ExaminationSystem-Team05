using exam_system.Domain.Entities.Quizzes;
using MediatR;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries
{
    public sealed record GetQuizReadinessDataQuery(Guid QuizId) : IRequest<Quiz?>;
}
