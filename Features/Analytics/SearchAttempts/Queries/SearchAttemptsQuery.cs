using exam_system.Common.Enums;
using exam_system.Features.Analytics.SearchAttempts.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Analytics.SearchAttempts.Queries;

public record SearchAttemptsQuery(
    Guid? QuizId,
    Guid? StudentId,
    AttemptStatus? Status,
    string SortDirection,
    int PageNumber,
    int PageSize) : IRequest<RequestResponse<PaginatedResult<AdminAttemptSearchDto>>>;
