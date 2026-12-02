using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess.Abstraction;

public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{

    //1-GetById
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);

    //2-Get All
    IQueryable<TEntity> GetAll();

    //3-Add
    Task AddAsync(TEntity entity, CancellationToken ct = default);
    //4-Update
    void Update(TEntity entity);
    //4-Delete
    void Delete(TEntity entity);

}