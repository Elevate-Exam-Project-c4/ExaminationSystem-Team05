using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public class EnrollDiplomaHandler(IGenericRepository<Diploma> diplomaRepo,IUnitOfWork unitOfWork)
    : IRequestHandler<EnrollDiplomaCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(EnrollDiplomaCommand request, CancellationToken cancellationToken)
    {
        var diploma = await diplomaRepo.GetAll()
            .Where(d => d.Id == request.DiplomaId
                        && !d.IsDeleted
                        && d.Quizzes.Any(q => !q.IsDeleted && q.Status == QuizStatus.Published))
            .Include(d => d.Enrollments
                .Where(e => e.StudentId == request.StudentId && !e.IsDeleted))
            .FirstOrDefaultAsync(cancellationToken);

        if (diploma is null)
            return RequestResponse.Fail(StatusCodes.Status404NotFound);

        if (diploma.Enrollments.Count != 0)
            return RequestResponse.Fail(StatusCodes.Status409Conflict);

        diploma.Enrollments.Add(new Enrollment
        {
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken); 
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return RequestResponse.Fail( StatusCodes.Status409Conflict,new Dictionary<string, string[]> { ["Enrollment"] = ["Already enrolled."] });
        }

        return RequestResponse.Ok();
    }
}