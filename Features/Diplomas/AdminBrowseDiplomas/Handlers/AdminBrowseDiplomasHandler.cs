using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOS;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Handlers
{
    public class AdminBrowseDiplomasHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminBrowseDiplomasQuery, RequestResponse<IEnumerable<AdminCreateDiplomasDTO>>>
    {
        public async Task<RequestResponse<IEnumerable<AdminCreateDiplomasDTO>>> Handle(AdminBrowseDiplomasQuery request, CancellationToken cancellationToken)
        {
            var diplomas = await unitOfWork.GetRepository<Diploma>().GetAll()
                .Where(w => w.IsDeleted==false)
                .Select(s => new AdminCreateDiplomasDTO(s.Title, s.Description!))
                .ToListAsync(cancellationToken: cancellationToken);
            return RequestResponse<IEnumerable<AdminCreateDiplomasDTO>>.Ok(diplomas);
        }
    }
}
