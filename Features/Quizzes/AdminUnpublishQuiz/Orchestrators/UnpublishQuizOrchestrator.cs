using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;

// Timeout finalization and the final state change each own their transaction.
public sealed record UnpublishQuizOrchestrator(Guid QuizId) : IRequest<RequestResponse<Guid>>;
