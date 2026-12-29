using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Commands
{
    public sealed record SaveAnswerCommand(
        Guid AttemptId,
        Guid QuestionId,
        Guid? SelectedOptionId,
        DateTime? ExpectedAnsweredAt,
        DateTime Deadline) : IRequest<RequestResponse>;
}
