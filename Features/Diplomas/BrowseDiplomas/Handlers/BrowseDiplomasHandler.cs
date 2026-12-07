using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Handlers
{
    public class BrowseDiplomasHandler(IGenericRepository<Diploma> diplomaRepo)
        : IRequestHandler<BrowseDiplomasQuery, RequestResponse<PaginatedResult<BrowseDiplomasDTO>>>
    {
        private const int MaxPageSize = 10;

        public async Task<RequestResponse<PaginatedResult<BrowseDiplomasDTO>>> Handle(
            BrowseDiplomasQuery request, CancellationToken cancellationToken)
        {
            var studentId = request.StudentId;
            var pageSize = request.PaginationDTO.PageSize;
            var pageIndex = request.PaginationDTO.PageIndex;

            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 1;
            if (pageSize > MaxPageSize) pageSize = MaxPageSize;

            var offset = ((long)pageIndex - 1) * pageSize;

            if (offset > int.MaxValue)
            {
                return RequestResponse<PaginatedResult<BrowseDiplomasDTO>>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["PageIndex"] = ["Page offset is too large."]
                    });
            }
            var diplomasQuery = diplomaRepo.GetAll().AsNoTracking().Where(d => !d.IsDeleted && d.Quizzes.Any(q =>!q.IsDeleted &&q.Status == QuizStatus.Published));
            var total = await diplomasQuery.CountAsync(cancellationToken);
            //helps preventing an unnecessary round trip
            //instead of hitting the db for an empty list if the total number of diplomas is 0 then there is no left diplomas to search for 
            if (total == 0)
                return RequestResponse<PaginatedResult<BrowseDiplomasDTO>>.Ok(
                    PaginatedResult<BrowseDiplomasDTO>.Create([], 0, pageIndex, pageSize));

            var diplomaQuizAttemptQuery = await diplomasQuery
                .OrderBy(d => d.Title)
                .ThenBy(d => d.Id)
                .Skip((int)offset)
                .Take(pageSize)
                .Select(d => new
                {
                    d.Id,
                    d.Title,
                    d.Description,

                    TotalQuizzes = d.Quizzes.Count(q =>
                        !q.IsDeleted && q.Status == QuizStatus.Published),

                    AttemptedQuizzes = d.Quizzes.Count(q =>
                        !q.IsDeleted && q.Status == QuizStatus.Published && q.Attempts.Any(a => !a.IsDeleted && a.StudentId == studentId && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut))),

                    PassedQuizzes = d.Quizzes.Count(q =>
                        !q.IsDeleted && q.Status == QuizStatus.Published &&
                        q.Attempts.Any(a => !a.IsDeleted && a.StudentId == studentId &&
                            (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut) &&
                            a.Passed == true)),

                    IsEnrolled = d.Enrollments.Any(e => !e.IsDeleted && e.StudentId == studentId)
                })
                .ToListAsync(cancellationToken);

            var diplomas = diplomaQuizAttemptQuery.Select(r => new BrowseDiplomasDTO(
                    r.Id,
                    r.Title,
                    r.Description ?? string.Empty,
                    r.TotalQuizzes,
                    r.AttemptedQuizzes,
                    r.PassedQuizzes,
                    r.TotalQuizzes > 0 && r.PassedQuizzes == r.TotalQuizzes,
                    r.IsEnrolled))
                .ToList();

            return RequestResponse<PaginatedResult<BrowseDiplomasDTO>>.Ok(
                PaginatedResult<BrowseDiplomasDTO>.Create(diplomas, total, pageIndex, pageSize));
        }
    }
}