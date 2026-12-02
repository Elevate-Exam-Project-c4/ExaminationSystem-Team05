namespace exam_system.Features.Identity.Login.DTOS
{
    public record LoginResponse(string AccessToken, UserInfoDto User,
        int ExpiresIn, string TokenType = "Bearer");
}
