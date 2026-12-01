using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Handlers
{
    public class AdminGetDiplomaDetailHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminGetDiplomaDetailQuery, RequestResponse<AdminGetDiplomaDetailDTO>>
    {
        public async Task<RequestResponse<AdminGetDiplomaDetailDTO>> Handle(AdminGetDiplomaDetailQuery request, CancellationToken cancellationToken)
        {
            var diplomaId = request.DiplomaId;
            var diploma = await unitOfWork.GetRepository<Diploma>().GetByIdAsync(diplomaId);
            if(diploma is null )
                return RequestResponse< AdminGetDiplomaDetailDTO>.Fail(StatusCodes.Status404NotFound);
            var dto = new AdminGetDiplomaDetailDTO(diploma.Title,diploma.Description);
            return RequestResponse<AdminGetDiplomaDetailDTO>.Ok(dto);
        }
    }
}
