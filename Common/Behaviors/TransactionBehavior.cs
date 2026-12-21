using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.Data.SqlClient;

namespace exam_system.Common.Behaviors;

public class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, ITransactionalRequest
    where TResponse : RequestResponse, new()
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        try
        {
            return await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var response = await next();

                if (response.Success)
                    await unitOfWork.SaveChangesAsync(ct);

                return response;
            }, ct, request.TransactionIsolationLevel);
        }
        catch (Exception ex) when (IsDeadlock(ex))
        {
            // SQL Server rolled back the victim transaction. Discard its tracked changes.
            unitOfWork.ClearChangeTracker();

            return new TResponse
            {
                Success = false,
                StatusCode = 409,
                Errors = new Dictionary<string, string[]>
                {
                    ["Concurrency"] = ["The operation conflicted with another request. Reload and retry."]
                }
            };
        }
    }

    private static bool IsDeadlock(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException sqlException &&
                sqlException.Errors.Cast<SqlError>().Any(error => error.Number == 1205))
                return true;
        }

        return false;
    }
}
