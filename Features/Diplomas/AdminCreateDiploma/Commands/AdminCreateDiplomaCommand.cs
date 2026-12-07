using exam_system.Features.Diplomas.AdminCreateDiploma.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Commands
{
    public sealed record AdminCreateDiplomaCommand(AdminCreateDiplomaDTO AdminCreateDiplomaDTO) : IRequest<RequestResponse<Guid>>;
}
