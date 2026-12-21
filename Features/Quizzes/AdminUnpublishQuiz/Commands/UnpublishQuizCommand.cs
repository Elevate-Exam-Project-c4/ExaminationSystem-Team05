using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;

internal sealed record UnpublishQuizCommand(Guid QuizId)
    : IRequest<RequestResponse<QuizUnpublishStateDto>>, ITransactionalRequest
{
    public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
}
