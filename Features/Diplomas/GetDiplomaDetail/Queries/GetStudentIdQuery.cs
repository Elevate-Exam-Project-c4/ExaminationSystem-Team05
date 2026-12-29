using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries
{
    public record GetStudentIdQuery:IRequest<Guid?>;
}
