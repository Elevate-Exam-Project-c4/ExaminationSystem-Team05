using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Commands
{
    public sealed record AdminUpdateDiplomaCommand(Guid DiplomaId, string Title, string? Description): IRequest<RequestResponse>;
}
