using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries
{
    public record AdminBrowseDiplomasQuery : IRequest<RequestResponse<IEnumerable<AdminCreateDiplomasDTO>>>;
}
