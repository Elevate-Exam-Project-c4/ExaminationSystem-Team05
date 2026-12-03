using exam_system.Domain.Common;
using exam_system.Features.Shared;

namespace exam_system.Persistence.DataAccess.Abstraction;

public interface IUnitOfWork
{
    public Task<int>  SaveChangesAsync(CancellationToken cancellationToken = default);
    
    Task<TResponse> ExecuteInTransactionAsync<TResponse>(
        Func<Task<TResponse>> operation, CancellationToken ct = default)
        where TResponse : RequestResponse;
}
