using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public sealed class ValidateSubmitAttemptQueryHandler
         : IRequestHandler<ValidateSubmitAttemptQuery, RequestResponse<SubmitAttemptValidationState>>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public ValidateSubmitAttemptQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<SubmitAttemptValidationState>> Handle(
            ValidateSubmitAttemptQuery request,
            CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;

            var attempt = await _attemptRepository
                .GetAll()
                .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
                .Select(a => new
                {
                    a.Id,
                    a.StudentId,
                    a.Status,
                    a.Deadline
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (attempt is null)
                return RequestResponse<SubmitAttemptValidationState>.Fail(404, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "Attempt not found or deleted." } }
                });
            if (attempt.StudentId != request.StudentId)
                return RequestResponse<SubmitAttemptValidationState>.Fail(403, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "You are not authorized to submit this attempt." } }
                });

            if (attempt.Status != AttemptStatus.InProgress)
                return RequestResponse<SubmitAttemptValidationState>.Ok(SubmitAttemptValidationState.AlreadyClosed);

            if (attempt.Deadline <= nowUtc)
                return RequestResponse<SubmitAttemptValidationState>.Ok(SubmitAttemptValidationState.Expired);

            return RequestResponse<SubmitAttemptValidationState>.Ok(SubmitAttemptValidationState.CanSubmit);
        }
    }
}
