
using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.EnrollDiploma.Handlers
{
    public class EnrollDiplomaHandler(IGenericRepository<Diploma> diplomaRepo,IUnitOfWork unitOfWork): IRequestHandler<EnrollDiplomaCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(EnrollDiplomaCommand request,CancellationToken cancellationToken)
        {

            var diplomaId = request.DiplomaId;
            var studentId = request.StudentId;
            var diploma = await diplomaRepo.GetByIdAsync(diplomaId);
            if (diploma is null || diploma.IsDeleted==true)
                return RequestResponse.Fail(StatusCodes.Status404NotFound);

            var alreadyEnrolledCheck = diploma.Enrollments.Any(e =>e.StudentId == studentId && !e.IsDeleted);

            if (alreadyEnrolledCheck)
                return RequestResponse.Fail(StatusCodes.Status409Conflict);

            var hasPublishedQuizzes = diploma.Quizzes.Any(q => q.Status == QuizStatus.Published);

            if (!hasPublishedQuizzes)
                return RequestResponse.Fail(StatusCodes.Status409Conflict);

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                DiplomaId = diplomaId,
                EnrolledAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            diploma.Enrollments.Add(enrollment);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse.Ok();
        }
    }
}
