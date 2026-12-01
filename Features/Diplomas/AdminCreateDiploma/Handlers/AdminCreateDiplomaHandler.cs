using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminCreateDiploma.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Handlers
{
    public class AdminCreateDiplomaHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminCreateDiplomaQuery, RequestResponse>
    {
        public async Task<RequestResponse> Handle(AdminCreateDiplomaQuery request, CancellationToken cancellationToken)
        {
            var data = request.AdminCreateDiplomaDTO;
            if (data is null)
                return  RequestResponse.Fail(StatusCodes.Status400BadRequest);
            var NewDiploma = new Diploma()
            {
                //Trim the inputs
                Title = data.Title.Trim(),
                Description = data.Description?.Trim()
            };
            await unitOfWork.GetRepository<Diploma>().AddAsync(NewDiploma);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse.Ok();
        }
    }
}
