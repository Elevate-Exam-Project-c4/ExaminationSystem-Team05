using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Orchestrators
{
    public record SaveAnswerOrchestrator(
         Guid AttemptId,
         Guid StudentId,
         Guid QuestionId,
         Guid? SelectedOptionId,
         int ExpectedNavigationVersion,
         DateTime? ExpectedAnsweredAt) : IRequest<RequestResponse>;
}
