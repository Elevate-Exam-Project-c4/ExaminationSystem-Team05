using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Handlers
{
    public class AdminDeleteDiplomaCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminDeleteDiplomaCommand,RequestResponse>
    {
        public async Task<RequestResponse> Handle(AdminDeleteDiplomaCommand request, CancellationToken cancellationToken)
        {
            var DiplomaId = request.DiplomaId;
            var diploma = await unitOfWork.GetRepository<Diploma>().GetByIdAsync(DiplomaId);
            if (diploma is null)
                return RequestResponse.Fail(StatusCodes.Status404NotFound);
            var diplomaEnrollment = await unitOfWork.GetRepository<Diploma>().GetAll()
                .Where(w=>w.Id==DiplomaId)
                .SelectMany(d => d.Enrollments)
                .AnyAsync(e => !e.IsDeleted, cancellationToken);

            if (diplomaEnrollment)
                return RequestResponse.Fail(StatusCodes.Status409Conflict);

            diploma.IsDeleted = true;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.Ok(StatusCodes.Status200OK);
        }
    }
}
