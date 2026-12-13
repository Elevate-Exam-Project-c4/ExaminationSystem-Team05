using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Handlers;

public class GetStudentActiveAttemptsHandler(IGenericRepository<QuizAttempt> attemptRepo):IRequestHandler<GetStudentActiveAttemptsQuery, List<StudentActiveAttemptDTO>>
{
    public async Task<List<StudentActiveAttemptDTO>> Handle(GetStudentActiveAttemptsQuery request,CancellationToken cancellationToken)
    {
        return await attemptRepo.GetAll()
            .Where(a => !a.IsDeleted && a.StudentId == request.StudentId &&a.Status == AttemptStatus.InProgress &&a.Deadline > DateTime.UtcNow)
            .Select(a => new StudentActiveAttemptDTO(a.QuizId,a.Id))
            .ToListAsync(cancellationToken);
    }
}