using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries
{
    public sealed record CheckQuizReadinessQueryOrchestrator(Guid QuizId) 
        : IRequest<RequestResponse<QuizReadinessDto>>;
}
