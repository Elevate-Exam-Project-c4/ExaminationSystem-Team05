namespace exam_system.Features.Shared.RefreshTokenService
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(Guid userId, CancellationToken ct = default);
    }
}
