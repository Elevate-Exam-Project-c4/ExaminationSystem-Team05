using exam_system.Domain.Entities.Identity;

namespace exam_system.Features.Shared.TokenService
{
    public interface IJwtService
    {
        AccessTokenResult GenerateAccessToken(Guid userId, string email, string fullName, string role);
    }
}