using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.SharedDTO;
using MediatR;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Orchestrators
{
    public record BrowseDiplomasOrchestrator(PaginationDTO PaginationDTO) : IRequest<RequestResponse<PaginatedResult<BrowseDiplomasDTO>>>;
}
