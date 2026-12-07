using exam_system.Features.Diplomas.AdminGetDiplomaDetail.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries
{
    public record AdminGetDiplomaDetailQuery(Guid DiplomaId) : IRequest<RequestResponse<AdminGetDiplomaDetailDTO>>;
}
