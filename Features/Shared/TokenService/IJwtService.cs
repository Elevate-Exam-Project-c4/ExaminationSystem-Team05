using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared.TokenService;

namespace exam_system.Features.Shared.Token
{
    public interface IJwtService
    {
        AccessTokenResult GenerateAccessToken(ApplicationUser user, string role);
    }
}