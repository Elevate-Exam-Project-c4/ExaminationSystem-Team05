using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Queries;

public sealed record BrowseDiplomasQuery(Guid StudentId, int PageIndex, int PageSize)
    : IRequest<RequestResponse<PaginatedResult<BrowseDiplomasDTO>>>;
