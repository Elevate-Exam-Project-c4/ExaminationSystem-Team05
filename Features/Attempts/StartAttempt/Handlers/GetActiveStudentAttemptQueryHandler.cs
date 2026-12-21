using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class GetActiveStudentAttemptQueryHandler(IGenericRepository<QuizAttempt> attemptRepo)
    : IRequestHandler<GetActiveStudentAttemptQuery, RequestResponse<ActiveStudentAttemptDto?>>
{
    public async Task<RequestResponse<ActiveStudentAttemptDto?>> Handle(
        GetActiveStudentAttemptQuery request, CancellationToken cancellationToken)
    {
        var active = await attemptRepo.GetAll()
            .Where(a => a.StudentId == request.StudentId && !a.IsDeleted
                && a.Status == AttemptStatus.InProgress)
            .Select(a => new ActiveStudentAttemptDto(a.Id, a.QuizId, a.Deadline))
            .SingleOrDefaultAsync(cancellationToken);

        return RequestResponse<ActiveStudentAttemptDto?>.Ok(active);
    }
}
