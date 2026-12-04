using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Handlers;

public class BrowseDiplomasHandler(IGenericRepository<Diploma> diplomaRepo)
    : IRequestHandler<BrowseDiplomasQuery, RequestResponse<PaginatedResult<BrowseDiplomasDTO>>>
{
    public async Task<RequestResponse<PaginatedResult<BrowseDiplomasDTO>>> Handle(
        BrowseDiplomasQuery request, CancellationToken cancellationToken)
    {
        if (request.PageIndex < 1 || request.PageSize is < 1 or > 100 ||
            ((long)request.PageIndex - 1) * request.PageSize > int.MaxValue)
            return RequestResponse<PaginatedResult<BrowseDiplomasDTO>>.Fail(400);

        var visible = diplomaRepo.GetAll().AsNoTracking()
            .Where(d => !d.IsDeleted &&
                d.Quizzes.Any(q => !q.IsDeleted && q.Status == QuizStatus.Published));

        var total = await visible.CountAsync(cancellationToken);
        var diplomas = await visible.OrderBy(d => d.Title).ThenBy(d => d.Id)
            .Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize)
            .Select(d => new BrowseDiplomasDTO(
                d.Id, d.Title, d.Description!,
                d.Quizzes.Count(q => !q.IsDeleted && q.Status == QuizStatus.Published),
                d.Quizzes.Count(q => !q.IsDeleted && q.Status == QuizStatus.Published &&
                    q.Attempts.Any(a => a.StudentId == request.StudentId && !a.IsDeleted &&
                        (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut))),
                d.Quizzes.Count(q => !q.IsDeleted && q.Status == QuizStatus.Published &&
                    q.Attempts.Any(a => a.StudentId == request.StudentId && !a.IsDeleted &&
                        (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut) && a.Passed == true)),
                d.Quizzes.Where(q => !q.IsDeleted && q.Status == QuizStatus.Published)
                    .All(q => q.Attempts.Any(a => a.StudentId == request.StudentId && !a.IsDeleted &&
                        (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut) && a.Passed == true))))
            .ToListAsync(cancellationToken);

        return RequestResponse<PaginatedResult<BrowseDiplomasDTO>>.Ok(
            PaginatedResult<BrowseDiplomasDTO>.Create(diplomas, total, request.PageIndex, request.PageSize));
    }
}
