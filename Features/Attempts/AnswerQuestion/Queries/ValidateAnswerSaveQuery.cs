using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Queries
{
    public sealed record ValidateAnswerSaveQuery(
        Guid AttemptId,
        Guid StudentId,
        Guid QuestionId,
        Guid? SelectedOptionId,
        int ExpectedNavigationVersion) : IRequest<RequestResponse<DateTime>>
    {
        internal const string ExpiredAttemptErrorKey = "AttemptExpired";
    }
}

