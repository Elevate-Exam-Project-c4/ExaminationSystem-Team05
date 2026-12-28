using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared;
using Microsoft.EntityFrameworkCore;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
{
    public sealed class GetOverAttemptsQueryHandler
      : IRequestHandler<GetOverAttemptsQuery, RequestResponse<List<Guid>>>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public GetOverAttemptsQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<List<Guid>>> Handle(
            GetOverAttemptsQuery request,
            CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;
            var studentId = request.StudentId;

            var overdueAttemptIds = await _attemptRepository
                .GetAll()
                .Where(a => !a.IsDeleted
                         && a.Status == AttemptStatus.InProgress
                         && a.Deadline <= nowUtc
                         && (studentId == null || a.StudentId == studentId))
                .OrderBy(a => a.Deadline)
                .Select(a => a.Id)
                .ToListAsync(cancellationToken);

            return RequestResponse<List<Guid>>.Ok(overdueAttemptIds);
        }
    }
}
