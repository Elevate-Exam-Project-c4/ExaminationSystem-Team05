using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators
{
    public sealed record GetDiplomaDetailsOrchestrator(Guid DiplomaId):IRequest<RequestResponse<GetDiplomaDetailsDTO>>;
}
