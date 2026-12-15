using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
{
    public sealed class ValidateAttemptExpiredQueryHandler
     : IRequestHandler<ValidateAttemptExpiredQuery, RequestResponse>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public ValidateAttemptExpiredQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse> Handle(ValidateAttemptExpiredQuery request,
            CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;

            var attempt = await _attemptRepository
                .GetAll()
                .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
                .Select(a => new
                {
                    a.Id,
                    a.Status,
                    a.Deadline
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (attempt is null)
                return RequestResponse.Fail(404, new Dictionary<string, string[]> { { "Attempt", new[] { "Attempt not found or deleted." } } });

            if (attempt.Status != AttemptStatus.InProgress)
                return RequestResponse.Fail(400, new Dictionary<string, string[]> { { "Attempt", new[] { "Attempt is already closed." } } });

            if (attempt.Deadline > nowUtc)
                return RequestResponse.Fail(409, new Dictionary<string, string[]> { { "Attempt", new[] { "Attempt deadline has not been reached yet." } } });

            return RequestResponse.Ok();
        }
    }
}
