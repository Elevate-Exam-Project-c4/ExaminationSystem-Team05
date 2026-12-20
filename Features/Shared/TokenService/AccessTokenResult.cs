namespace exam_system.Features.Shared.TokenService
{
    public sealed record AccessTokenResult(string Token, DateTime ExpiresAt);
}
