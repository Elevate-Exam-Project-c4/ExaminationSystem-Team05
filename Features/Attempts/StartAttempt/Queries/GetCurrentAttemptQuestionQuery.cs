using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries;

// Shared read-only current-position query for Start, Resume and future Navigation.
public sealed record GetCurrentAttemptQuestionQuery(Guid AttemptId, Guid StudentId)
    : IRequest<RequestResponse<CurrentAttemptQuestionDto>>;
