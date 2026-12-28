using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries;

internal sealed record GetQuizStartDataQuery(Guid QuizId, Guid StudentId)
    : IRequest<RequestResponse<QuizStartDataDto>>;
