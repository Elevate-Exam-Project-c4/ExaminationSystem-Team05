using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Commands;

// The publish orchestrator validates readiness and owns the transaction.
internal sealed record PublishQuizCommand(Guid QuizId) : IRequest<RequestResponse<Guid>>;
