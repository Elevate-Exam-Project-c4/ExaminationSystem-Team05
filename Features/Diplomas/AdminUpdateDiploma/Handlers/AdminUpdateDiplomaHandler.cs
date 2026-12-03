using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Handlers
{
    public class AdminUpdateDiplomaHandler(IUnitOfWork unitOfWork,IGenericRepository<Diploma> diplomaRepo)
        : IRequestHandler<AdminUpdateDiplomaCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle( AdminUpdateDiplomaCommand request,CancellationToken cancellationToken)
        {
            var data = request.AdminUpdateDiplomaDTO;

            if (data is null)
                return RequestResponse.Fail(StatusCodes.Status400BadRequest);

            var diploma = await diplomaRepo.GetByIdAsync(data.DiplomaId);

            if (diploma is null)
                return RequestResponse.Fail(StatusCodes.Status404NotFound);

            diploma.Title = data.Title; 
            diploma.Description = data.Description;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.Ok();
        }
    }
}