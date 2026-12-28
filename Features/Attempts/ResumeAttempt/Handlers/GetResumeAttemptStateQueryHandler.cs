using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ResumeAttempt.Handlers;

internal sealed class GetResumeAttemptStateQueryHandler(IGenericRepository<QuizAttempt> attemptRepo)
    : IRequestHandler<GetResumeAttemptStateQuery, RequestResponse<ResumeAttemptStateDto>>
{
    public async Task<RequestResponse<ResumeAttemptStateDto>> Handle(
        GetResumeAttemptStateQuery request, CancellationToken cancellationToken)
    {
        var attempt = await attemptRepo.GetAll()
            .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
            .Select(a => new { a.StudentId, a.Status, a.Deadline })
            .SingleOrDefaultAsync(cancellationToken);

        if (attempt is null)
            return RequestResponse<ResumeAttemptStateDto>.Fail(404, new Dictionary<string, string[]>
            {
                [nameof(request.AttemptId)] = ["Attempt not found."]
            });

        if (attempt.StudentId != request.StudentId)
            return RequestResponse<ResumeAttemptStateDto>.Fail(403, new Dictionary<string, string[]>
            {
                [nameof(request.AttemptId)] = ["Attempt does not belong to this student."]
            });

        return RequestResponse<ResumeAttemptStateDto>.Ok(new(attempt.Status, attempt.Deadline));
    }
}
