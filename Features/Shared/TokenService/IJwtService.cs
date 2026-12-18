using exam_system.Domain.Entities.Identity;

namespace exam_system.Features.Shared.Token
{
    public interface IJwtService
    {
        string GenerateAccessToken(Guid userId, string email, string fullName, string role);
    }
}
