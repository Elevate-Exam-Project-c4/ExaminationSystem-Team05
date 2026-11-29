using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;

namespace exam_system.Persistence.DataAccess.Implementation;

public class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    
    private readonly Dictionary<Type, object> _repositories = [];
    public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
    {
        var entityType = typeof(TEntity);
        if (_repositories.TryGetValue(entityType, value: out var repository))
        {
            return (IGenericRepository<TEntity>)repository;
        }
        var newRepo = new GenericRepository<TEntity>(dbContext);
        _repositories[entityType] = newRepo;
        return newRepo;
    }
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) 
       => dbContext.SaveChangesAsync(cancellationToken);

}
