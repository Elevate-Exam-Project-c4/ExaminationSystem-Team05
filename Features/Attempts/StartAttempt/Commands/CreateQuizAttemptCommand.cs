using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Commands;

// The creation orchestrator owns the eligibility checks and transaction.
internal sealed record CreateQuizAttemptCommand(
    Guid StudentId, QuizStartDataDto Quiz, DateTime StartTime)
    : IRequest<RequestResponse<Guid>>;
