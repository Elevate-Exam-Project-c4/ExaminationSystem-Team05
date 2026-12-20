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
            if (request is null || string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 3)
                return RequestResponse.Fail(StatusCodes.Status400BadRequest);

            var diploma = await diplomaRepo.GetByIdAsync(request.DiplomaId);

            if (diploma is null || diploma.IsDeleted)
                return RequestResponse.Fail(StatusCodes.Status404NotFound);

            diploma.Title = request.Title.Trim();
            diploma.Description = request.Description?.Trim();
            diploma.UpdatedAt = DateTime.UtcNow;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.Ok();
        }
    }
}
