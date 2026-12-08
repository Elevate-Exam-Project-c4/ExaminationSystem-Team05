using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Analytics.GetAdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Handlers
{
    public class GetTotalDiplomasQueryHandler(IGenericRepository<Diploma> diplomaRepo) : IRequestHandler<GetTotalDiplomasQuery, RequestResponse<int>>
    {
        private readonly IGenericRepository<Diploma> diplomaRepo = diplomaRepo;

        public  async Task<RequestResponse<int>> Handle(GetTotalDiplomasQuery request, CancellationToken cancellationToken)
        {
            var totalDiplomas = await diplomaRepo.GetAll().Where(d => !d.IsDeleted).CountAsync(cancellationToken);

            return RequestResponse<int>.Ok(totalDiplomas);

        }
    }
    
}
