using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Handlers
{
    public class AdminGetDiplomaDetailHandler(IGenericRepository<Diploma> diplomaRepo) : IRequestHandler<AdminGetDiplomaDetailsQuery, RequestResponse<AdminGetDiplomaDetailDTO>>
    {
        public async Task<RequestResponse<AdminGetDiplomaDetailDTO>> Handle(AdminGetDiplomaDetailsQuery request, CancellationToken cancellationToken)
        {
            var diplomaId = request.DiplomaId;
            var dto = await diplomaRepo.GetAll()
            .AsNoTracking()
            .Where(d =>  d.Id == request.DiplomaId && !d.IsDeleted)
            .Select(d => new AdminGetDiplomaDetailDTO( d.Title,d.Description))
            .FirstOrDefaultAsync(cancellationToken);

            if (dto is null )
                return RequestResponse< AdminGetDiplomaDetailDTO>.Fail(StatusCodes.Status404NotFound);
            return RequestResponse<AdminGetDiplomaDetailDTO>.Ok(dto);
        }
    }
}
