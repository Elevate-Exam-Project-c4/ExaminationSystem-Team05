using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using MediatR;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Queries
{
    public record GetCurrentStudentIdQuery : IRequest<Guid?>;

}
