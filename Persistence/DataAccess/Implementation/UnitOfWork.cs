using exam_system.Domain.Common;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;
using Microsoft.EntityFrameworkCore;
using System.Data;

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

    public void ClearChangeTracker() => dbContext.ChangeTracker.Clear();

    public async Task<TResponse> ExecuteInTransactionAsync<TResponse>(
    Func<Task<TResponse>> operation,
    CancellationToken ct = default,
    IsolationLevel? isolationLevel = null)
    where TResponse : RequestResponse
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = isolationLevel is { } level
                ? await dbContext.Database.BeginTransactionAsync(level, ct)
                : await dbContext.Database.BeginTransactionAsync(ct);
            var result = await operation();

            if (!result.Success)
            {
                await transaction.RollbackAsync(ct);
                return result;
            }

            await transaction.CommitAsync(ct);
            return result;
        });
    }

}