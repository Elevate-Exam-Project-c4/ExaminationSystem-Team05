using exam_system.Features.Attempts.StartAttempt.DTOs;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public record GetQuestionsSnapshotQuery(Guid QuizId) : IRequest<List<QuestionDto>>;

}
