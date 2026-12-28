using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.QueryHandler
{
    public class StudentEnrolmentHandler(IGenericRepository<Enrollment> repo): IRequestHandler<StudentEnrolmentQuery, bool>
    {
        public async Task<bool> Handle(StudentEnrolmentQuery r, CancellationToken ct) =>
            await repo.GetAll().AnyAsync(e => e.StudentId == r.StudentId
                && e.DiplomaId == r.DiplomaId && !e.IsDeleted, ct);
    }

}
