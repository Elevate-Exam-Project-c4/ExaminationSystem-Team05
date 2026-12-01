namespace exam_system.Features.Identity.Login.Commands
{
    public record LoginResponse(
        string AccessToken,
        UserInfoDto User,
        string TokenType = "Bearer",
        int ExpiresIn = 900);
}
