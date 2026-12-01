using exam_system.Features.Diplomas.AdminCreateDiploma.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Queries
{
    public record AdminCreateDiplomaQuery(AdminCreateDiplomaDTO AdminCreateDiplomaDTO) : IRequest<RequestResponse>;
}
