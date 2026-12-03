using exam_system.Domain.Entities.Identity;

namespace exam_system.Features.Shared.Token
{
    public interface IJwtService
    {
        string GenerateAccessToken(ApplicationUser user, string role);
    }
}
