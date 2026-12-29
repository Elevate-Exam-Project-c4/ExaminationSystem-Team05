namespace exam_system.Features.Identity.Login.DTOS
{
    public record CompleteLoginSessionResult(
        string AccessToken,
        string RawRefreshToken,
        DateTime RefreshTokenExpiresAt,
        LoginSessionResult User);
}
