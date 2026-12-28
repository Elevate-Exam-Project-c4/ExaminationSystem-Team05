using exam_system.Features.Attempts.StartAttempt.DTOs;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public sealed record  GetQuizStartQuery(Guid QuizId) : IRequest<QuizStartDto?>;
}
