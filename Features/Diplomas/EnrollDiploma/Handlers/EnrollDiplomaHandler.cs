using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.EnrollDiploma.Handlers;

public class EnrollDiplomaHandler(
    IGenericRepository<Diploma> diplomaRepo, IUnitOfWork unitOfWork)
    : IRequestHandler<EnrollDiplomaCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        EnrollDiplomaCommand request, CancellationToken cancellationToken)
    {
        if (request.DiplomaId == Guid.Empty || request.StudentId == Guid.Empty)
            return RequestResponse.Fail(StatusCodes.Status400BadRequest);

        var state = await diplomaRepo.GetAll().AsTracking()
            .Where(d => d.Id == request.DiplomaId && !d.IsDeleted &&
                d.Quizzes.Any(q => !q.IsDeleted && q.Status == QuizStatus.Published))
            .Select(d => new
            {
                Diploma = d,
                AlreadyEnrolled = d.Enrollments.Any(e => e.StudentId == request.StudentId)
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (state is null)
            return RequestResponse.Fail(StatusCodes.Status404NotFound);
        if (state.AlreadyEnrolled)
            return RequestResponse.Fail(StatusCodes.Status409Conflict);

        var now = DateTime.UtcNow;
        state.Diploma.Enrollments.Add(new Enrollment
        {
            StudentId = request.StudentId,
            DiplomaId = request.DiplomaId,
            EnrolledAt = now,
            CreatedAt = now,
            UpdatedAt = now
        });

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            unitOfWork.ClearChangeTracker();
            return RequestResponse.Fail(StatusCodes.Status409Conflict);
        }

        return RequestResponse.Ok(StatusCodes.Status201Created);
    }
}
