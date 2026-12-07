using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.SharedDTO;
using MediatR;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Queries
{
    public record BrowseDiplomasQuery(Guid StudentId,  int PageSize,int PageIndex) : 
        IRequest<RequestResponse<PaginatedResult<BrowseDiplomasDTO>>>;
}

