using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess.Abstraction;

public interface IUnitOfWork
{
    
    IGenericRepository<TEntity> GetRepository<TEntity>()
        where TEntity : BaseEntity;
    public Task<int>  SaveChangesAsync(CancellationToken cancellationToken = default);
}
