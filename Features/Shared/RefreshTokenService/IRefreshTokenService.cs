using exam_system.Features.Identity.Login.DTOS;

namespace exam_system.Features.Shared.RefreshTokenService
{
    public interface IRefreshTokenService
    {
        RefreshTokenResult Generate();
        string Hash(string rawToken);
    }
}