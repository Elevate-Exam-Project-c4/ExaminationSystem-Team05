using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOS;
using exam_system.Features.Shared;
using exam_system.Features.Shared.SharedDTO;
using MediatR;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries
{
    public record AdminBrowseDiplomasQuery(PaginationDTO PaginationDTO) : IRequest<RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>>;
}