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
    public class BrowseDiplomasHandler(IGenericRepository<Diploma> diplomaRepo): IRequestHandler<BrowseDiplomasQuery, RequestResponse<PaginatedResult<BrowseDiplomasDTO>>>
    {
        private const int MaxPageSize = 10;

        public async Task<RequestResponse<PaginatedResult<BrowseDiplomasDTO>>> Handle(  BrowseDiplomasQuery request, CancellationToken cancellationToken)
        {
            var pageIndex = request.PaginationDTO.PageIndex;
            if (pageIndex < 1) pageIndex = 1;

            var pageSize = request.PaginationDTO.PageSize;
            if (pageSize < 1) pageSize = 1;
            if (pageSize > MaxPageSize) pageSize = MaxPageSize;

            var visible = diplomaRepo.GetAll().AsNoTracking().Where(d => d.Quizzes.Any(q => q.Status == QuizStatus.Published));

            var total = await visible.CountAsync(cancellationToken);  

            if (total == 0)
                return RequestResponse<PaginatedResult<BrowseDiplomasDTO>>.Ok( PaginatedResult<BrowseDiplomasDTO>.Create([], 0, pageIndex, pageSize));

            var diplomas = await visible
                .OrderBy(d => d.Title)
                .ThenBy(d => d.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new BrowseDiplomasDTO(
                    d.Id,
                    d.Title,
                    d.Description!,
                    d.Quizzes.Count(q => q.Status == QuizStatus.Published),
                    d.Quizzes.Count(q => q.Status == QuizStatus.Published &&
                        q.Attempts.Any(a => a.Status == AttemptStatus.Submitted)),
                    d.Quizzes.Count(q => q.Status == QuizStatus.Published &&
                        q.Attempts.Any(a => a.Status == AttemptStatus.Submitted && a.Passed == true)),
                    d.Quizzes
                        .Where(q => q.Status == QuizStatus.Published)
                        .All(q => q.Attempts.Any(a => a.Status == AttemptStatus.Submitted && a.Passed == true))))
                .ToListAsync(cancellationToken);

            return RequestResponse<PaginatedResult<BrowseDiplomasDTO>>.Ok(
                PaginatedResult<BrowseDiplomasDTO>.Create(diplomas, total, pageIndex, pageSize));
        }
    }
}