using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOS;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Handlers
{
    public class AdminBrowseDiplomasHandler(IGenericRepository<Diploma> diplomaRepo) : IRequestHandler<AdminBrowseDiplomasQuery, RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>>
    {
        private const int MaxPageSize = 10;

        public async Task<RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>> Handle(AdminBrowseDiplomasQuery request, CancellationToken cancellationToken)
        {
            var pageIndex = request.PaginationDTO.PageIndex;


            var pageSize = request.PaginationDTO.PageSize;

            if (pageIndex < 1 || pageSize < 1 || pageSize > MaxPageSize || ((long)pageIndex - 1) * pageSize > int.MaxValue)
                return RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>.Fail(400);

             

            var total = await diplomaRepo.GetAll().Where(d => !d.IsDeleted)
                .CountAsync(cancellationToken);

            if (total == 0)
                return RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>.Ok( PaginatedResult<AdminBrowseDiplomaDto>.Create([], 0, pageIndex, pageSize));

            var diplomas = await diplomaRepo.GetAll().Where(d => !d.IsDeleted)
                .OrderBy(d => d.Title)
                .ThenBy(d => d.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new AdminBrowseDiplomaDto(d.Id, d.Title, d.Description!))
                .ToListAsync(cancellationToken);

            return RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>.Ok(PaginatedResult<AdminBrowseDiplomaDto>.Create(diplomas, total, pageIndex, pageSize));
        }
    }
}
