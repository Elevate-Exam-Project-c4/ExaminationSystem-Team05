using exam_system.Features.Diplomas.AdminUpdateDiploma.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Commands
{
    public record AdminUpdateDiplomaCommand(AdminUpdateDiplomaDTO AdminUpdateDiplomaDTO):IRequest<RequestResponse>;
}
