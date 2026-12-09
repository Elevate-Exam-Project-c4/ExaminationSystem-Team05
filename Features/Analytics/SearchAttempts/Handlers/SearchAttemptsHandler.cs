using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.SearchAttempts.DTOs;
using exam_system.Features.Analytics.SearchAttempts.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.SearchAttempts.Handlers;

public class SearchAttemptsHandler(IGenericRepository<QuizAttempt> repository)
    : IRequestHandler<SearchAttemptsQuery, RequestResponse<PaginatedResult<AdminAttemptSearchDto>>>
{
    private readonly IGenericRepository<QuizAttempt> _repository = repository;

    public async Task<RequestResponse<PaginatedResult<AdminAttemptSearchDto>>> Handle(
        SearchAttemptsQuery request,
        CancellationToken cancellationToken)
    {
        var attemptsQuery = _repository.GetAll()
            .AsNoTracking()
            .Where(a => !a.IsDeleted);

        if (request.QuizId.HasValue)
        {
            var quizId = request.QuizId.Value;
            attemptsQuery = attemptsQuery.Where(a => a.QuizId == quizId);
        }

        if (request.StudentId.HasValue)
        {
            var studentId = request.StudentId.Value;
            attemptsQuery = attemptsQuery.Where(a => a.StudentId == studentId);
        }

        if (request.Status.HasValue)
        {
            var status = request.Status.Value;
            attemptsQuery = attemptsQuery.Where(a => a.Status == status);
        }

        var totalCount = await attemptsQuery.CountAsync(cancellationToken);

        if (totalCount == 0)
        {
            return RequestResponse<PaginatedResult<AdminAttemptSearchDto>>.Ok(
                PaginatedResult<AdminAttemptSearchDto>.Create([], 0, request.PageNumber, request.PageSize));
        }

        var isAscending = string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);

        var orderedQuery = isAscending
            ? attemptsQuery.OrderBy(a => a.SubmittedAt).ThenBy(a => a.Id)
            : attemptsQuery.OrderByDescending(a => a.SubmittedAt).ThenByDescending(a => a.Id);

        var offset = checked((int)(((long)request.PageNumber - 1) * request.PageSize));

        var page = await orderedQuery
            .Skip(offset)
            .Take(request.PageSize)
            .Select(a => new
            {
                a.Id,
                a.QuizId,
                a.QuizTitleSnapshot,
                a.StudentId,
                a.Status,
                a.StartTime,
                a.Deadline,
                a.SubmittedAt,
                a.Score,
                a.Passed
            })
            .ToListAsync(cancellationToken);

        var items = page
            .Select(a => new AdminAttemptSearchDto
            {
                AttemptId = a.Id,
                QuizId = a.QuizId,
                QuizTitle = a.QuizTitleSnapshot,
                StudentId = a.StudentId,
                Status = a.Status.ToString(),
                StartTime = a.StartTime,
                Deadline = a.Deadline,
                SubmittedAt = a.SubmittedAt,
                Score = a.Score,
                Passed = a.Passed
            })
            .ToList();

        var paginatedResult = PaginatedResult<AdminAttemptSearchDto>.Create(
            items,
            totalCount,
            request.PageNumber,
            request.PageSize);

        return RequestResponse<PaginatedResult<AdminAttemptSearchDto>>.Ok(paginatedResult);
    }
}
