using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Orchestrators;

// The resume read is nontransactional; the timeout workflow owns its transaction.
public sealed record ResumeAttemptOrchestrator(Guid AttemptId, Guid StudentId)
    : IRequest<RequestResponse<ResumeAttemptDto>>;
