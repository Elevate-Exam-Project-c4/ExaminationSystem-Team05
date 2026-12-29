using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries
{
    public sealed record GetQuizReadinessDataQuery(Guid QuizId) 
        : IRequest<RequestResponse<QuizReadinessDataDto>>;
}
