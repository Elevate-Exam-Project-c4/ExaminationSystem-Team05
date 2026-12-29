using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Register.Commands
{
    public sealed record RegisterAccountOrchestrator(
        string FullName,
        string Email,
        string Password,
        string NormalizedEmail,
        string CodeHash,
        DateTime ExpiresAt)
        : IRequest<RequestResponse<Guid>>, ITransactionalRequest;
}
