using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using MediatR;
using System.Security.Claims;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Handlers
{
    public class GetCurrentStudentIdHandler(IHttpContextAccessor accessor) : IRequestHandler<GetCurrentStudentIdQuery, Guid?>
    {
        
        public Task<Guid?> Handle(GetCurrentStudentIdQuery request, CancellationToken cancellationToken)
        {
            var claim = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? studentId = Guid.TryParse(claim, out var id) ? id : null;
            return Task.FromResult(studentId);
        }
    }
}