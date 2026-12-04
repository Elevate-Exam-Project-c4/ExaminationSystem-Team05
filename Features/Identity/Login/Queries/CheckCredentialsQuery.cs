using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Login.Queries
{
    public record CheckCredentialsQuery(string Email, string Password)
        : IRequest<RequestResponse<CredentialCheckResult>>;


    public record CredentialCheckResult(
        Guid? UserId, bool PasswordValid, bool IsLocked, string? SecurityStamp = null);
}