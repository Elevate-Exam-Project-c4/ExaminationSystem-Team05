using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Handlers;

public sealed class AdminBrowseQuizzesQueryHandler(IGenericRepository<Quiz> quizRepo)
    : IRequestHandler<AdminBrowseQuizzesQuery, RequestResponse<PaginatedResult<AdminQuizListItemDto>>>
{
    public async Task<RequestResponse<PaginatedResult<AdminQuizListItemDto>>> Handle(
        AdminBrowseQuizzesQuery request, CancellationToken cancellationToken)
    {
        var quizzes = quizRepo.GetAll().Where(q => !q.IsDeleted && !q.Diploma.IsDeleted);

        if (request.DiplomaId is { } diplomaId)
            quizzes = quizzes.Where(q => q.DiplomaId == diplomaId);

        if (request.Status is { } status)
            quizzes = quizzes.Where(q => q.Status == status);

        var searchTerm = request.SearchTerm?.Trim();
        if (!string.IsNullOrEmpty(searchTerm))
            quizzes = quizzes.Where(q => q.Title.Contains(searchTerm));

        var offset = checked((int)(((long)request.PageNumber - 1) * request.PageSize));
        var total = await quizzes.CountAsync(cancellationToken);

        var items = offset >= total
            ? []
            : await quizzes.OrderBy(q => q.Title).ThenBy(q => q.Id)
                .Skip(offset)
                .Take(request.PageSize)
                .Select(q => new AdminQuizListItemDto(
                    q.Id, q.Title, q.DiplomaId, q.Diploma.Title,
                    q.Status, q.StartDate, q.EndDate, q.DurationMinutes))
                .ToListAsync(cancellationToken);

        return RequestResponse<PaginatedResult<AdminQuizListItemDto>>.Ok(
            PaginatedResult<AdminQuizListItemDto>.Create(items, total, request.PageNumber, request.PageSize));
    }
}
