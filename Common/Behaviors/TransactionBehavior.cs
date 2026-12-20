using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Common.Behaviors;

public class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, ITransactionalRequest
    where TResponse : RequestResponse
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        return await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var response = await next();

            if (response.Success)
                await unitOfWork.SaveChangesAsync(ct);

            return response;
        }, ct,request.TransactionIsolationLevel);
    }
}