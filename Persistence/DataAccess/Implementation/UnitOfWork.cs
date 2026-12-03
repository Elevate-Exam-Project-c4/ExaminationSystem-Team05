using exam_system.Domain.Common;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess.Implementation;

public class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
   
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) 
       => dbContext.SaveChangesAsync(cancellationToken);
    
    public async Task<TResponse> ExecuteInTransactionAsync<TResponse>(
        Func<Task<TResponse>> operation, CancellationToken ct = default)
        where TResponse : RequestResponse
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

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
