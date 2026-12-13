using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using MediatR;
using System.Security.Claims;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Handlers
{
    public class GetStudentIdHandler(IHttpContextAccessor accessor) : IRequestHandler<GetStudentIdQuery,Guid?>
    {
        public Task<Guid?> Handle(GetStudentIdQuery request, CancellationToken cancellationToken)
        {
            var claim = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            Guid? studentId = Guid.TryParse(claim, out var id) ? id : null;
            return Task.FromResult(studentId);
        }
    }
}
