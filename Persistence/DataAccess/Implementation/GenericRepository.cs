using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess.Implementation;

public class GenericRepository<TEntity>(AppDbContext dbContext) 
    : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    public async Task<TEntity?> GetByIdAsync(Guid id)
    {
        return await dbContext.Set<TEntity>()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public IQueryable<TEntity> GetAll()
    {
        return dbContext.Set<TEntity>().AsNoTracking();
    }

    public async Task AddAsync(TEntity entity)
    {
        await dbContext.Set<TEntity>().AddAsync(entity);
    }
    public void Add(TEntity entity)
    {
        dbContext.Set<TEntity>().Add(entity);
    }
    public void Update(TEntity entity)
    {
        dbContext.Set<TEntity>().Update(entity);
    }

    public void Delete(TEntity entity)
    {
        dbContext.Set<TEntity>().Remove(entity);
    }
}
