using exam_system.Features.Attempts.StartAttempt.Queries;
using MediatR;
using System.Security.Claims;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.QueryHandler
{
    public class GetStudentIdForQuizAttemptHandler(IHttpContextAccessor accessor) : IRequestHandler<GetStudentIdForQuizAttemptQuery, Guid?>
    {
        public Task<Guid?> Handle(GetStudentIdForQuizAttemptQuery request, CancellationToken cancellationToken)
        {
            var claim = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            Guid? studentId = Guid.TryParse(claim, out var id) ? id : null;
            return Task.FromResult(studentId);
        }
    }
}
