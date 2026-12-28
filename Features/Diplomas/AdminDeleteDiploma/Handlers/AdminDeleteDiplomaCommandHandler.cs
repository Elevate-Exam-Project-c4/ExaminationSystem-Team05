using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Handlers
{
    public class AdminDeleteDiplomaCommandHandler(IUnitOfWork unitOfWork, IGenericRepository<Diploma> diplomaRepo) : IRequestHandler<AdminDeleteDiplomaCommand,RequestResponse>
    {
        public async Task<RequestResponse> Handle(AdminDeleteDiplomaCommand request, CancellationToken cancellationToken)
        {
            var DiplomaId = request.DiplomaId;
            var diploma = await diplomaRepo.GetByIdAsync(DiplomaId);
            if (diploma is null || diploma.IsDeleted)
                return RequestResponse.Fail(StatusCodes.Status404NotFound);
            var diplomaEnrollment = await diplomaRepo.GetAll()
                .Where(w=>w.Id==DiplomaId)
                .SelectMany(d => d.Enrollments)
                .AnyAsync(e => !e.IsDeleted, cancellationToken);    
            if (diplomaEnrollment)
                return RequestResponse.Fail(StatusCodes.Status409Conflict);

            diploma.IsDeleted = true;
            diploma.DeletedAt = DateTime.UtcNow;
            diploma.UpdatedAt = diploma.DeletedAt.Value;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.Ok(StatusCodes.Status200OK);
        }
    }
}
