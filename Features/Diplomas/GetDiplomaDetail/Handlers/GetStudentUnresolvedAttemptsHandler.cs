using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Handlers
{
    public class GetStudentUnresolvedAttemptsHandler(IGenericRepository<QuizAttempt> attemptRepo): IRequestHandler<GetStudentUnresolvedAttemptsQuery,List<StudentUnresolvedAttemptDTO>>
    {

        public async Task<List<StudentUnresolvedAttemptDTO>> Handle(GetStudentUnresolvedAttemptsQuery request,CancellationToken cancellationToken)
            => await attemptRepo.GetAll()
                   .Where(a =>!a.IsDeleted && a.StudentId == request.StudentId && a.Status == AttemptStatus.InProgress)
                   .Select(a => new StudentUnresolvedAttemptDTO(a.QuizId, a.Id,a.Deadline))
                   .ToListAsync(cancellationToken);
    }
}