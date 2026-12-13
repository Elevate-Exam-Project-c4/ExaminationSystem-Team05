using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Handlers
{
    public class AdminCreateDiplomaHandler(IUnitOfWork unitOfWork , IGenericRepository<Diploma> diplomaRepo) : IRequestHandler<AdminCreateDiplomaCommand, RequestResponse<Guid>>
    {
        public async Task<RequestResponse<Guid>> Handle(AdminCreateDiplomaCommand request, CancellationToken cancellationToken)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 3)
                return  RequestResponse<Guid>.Fail(StatusCodes.Status400BadRequest);
            var NewDiploma = new Diploma()
            {
                Title = request.Title.Trim(),
                Description = request.Description?.Trim()
            };
            await diplomaRepo.AddAsync(NewDiploma, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<Guid>.Ok(NewDiploma.Id, StatusCodes.Status201Created);
        }
    }
}
