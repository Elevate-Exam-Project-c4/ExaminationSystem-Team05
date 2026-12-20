using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries
{
    public sealed record GetDiplomaDetailsQuery(Guid DiplomaId , Guid StudentId):IRequest<RequestResponse<GetDiplomaDetailsDTO>>;
}
