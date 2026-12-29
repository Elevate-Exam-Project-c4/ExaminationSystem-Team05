using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Orchestrators;

// Expiry finalization and new-attempt creation own independent transactions.
public sealed record StartQuizAttemptOrchestrator(Guid QuizId, Guid StudentId)
    : IRequest<RequestResponse<StartAttemptOutcomeDto>>;
