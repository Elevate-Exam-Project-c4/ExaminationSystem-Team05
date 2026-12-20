using System.Data;

namespace exam_system.Common.Behaviors;


public interface ITransactionalRequest
{
    IsolationLevel? TransactionIsolationLevel => null;
}