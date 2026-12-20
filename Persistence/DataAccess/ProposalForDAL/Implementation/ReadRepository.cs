using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.ProposalForDAL.Abstarction;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess.ProposalForDAL.Implementation;
//So i dont have to inject the unitOfWork because there is no need of SaveChanges 
//Seperate the repos itself into read and write and the unitOfWork has SaveChanges only 
//Just a Proposal i dont know how right this is .........................?!@#$%
public class ReadRepository<TEntity>(AppDbContext dbContext)
    : IReadRepository<TEntity> where TEntity : BaseEntity
{
    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public IQueryable<TEntity> GetAll() =>
        dbContext.Set<TEntity>().AsNoTracking();
}