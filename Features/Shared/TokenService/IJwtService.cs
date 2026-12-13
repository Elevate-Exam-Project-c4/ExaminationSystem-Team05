using exam_system.Domain.Entities.Identity;

namespace exam_system.Features.Shared.TokenService
{
    public interface IJwtService
    {
        AccessTokenResult GenerateAccessToken(ApplicationUser user, string role);
    }
}