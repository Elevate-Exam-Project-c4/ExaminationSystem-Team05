using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Queries;

internal sealed record GetResumeAttemptStateQuery(Guid AttemptId, Guid StudentId)
    : IRequest<RequestResponse<ResumeAttemptStateDto>>;
