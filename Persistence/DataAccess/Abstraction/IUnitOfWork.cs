using exam_system.Domain.Common;
using exam_system.Features.Shared;
using System.Data;

namespace exam_system.Persistence.DataAccess.Abstraction;

public interface IUnitOfWork
{

    IGenericRepository<TEntity> GetRepository<TEntity>()
        where TEntity : BaseEntity;
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    void ClearChangeTracker();

    Task<TResponse> ExecuteInTransactionAsync<TResponse>(
    Func<Task<TResponse>> operation,
    CancellationToken ct = default,
    IsolationLevel? isolationLevel = null)
    where TResponse : RequestResponse;
}