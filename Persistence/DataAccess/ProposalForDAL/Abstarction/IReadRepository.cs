using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess.ProposalForDAL.Abstarction;

public interface IReadRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    IQueryable<TEntity> GetAll();
}