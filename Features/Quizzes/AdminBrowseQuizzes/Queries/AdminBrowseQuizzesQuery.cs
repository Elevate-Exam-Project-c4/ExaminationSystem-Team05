using exam_system.Common.Enums;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;

public sealed record AdminBrowseQuizzesQuery(
    Guid? DiplomaId, QuizStatus? Status, string? SearchTerm, int PageNumber, int PageSize)
    : IRequest<RequestResponse<PaginatedResult<AdminQuizListItemDto>>>;
