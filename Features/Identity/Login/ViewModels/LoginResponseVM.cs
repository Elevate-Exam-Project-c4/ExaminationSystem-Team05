using exam_system.Features.Identity.Login.DTOS;

namespace exam_system.Features.Identity.Login.ViewModels
{
    public sealed record LoginResponseVM(string AccessToken, UserInfoVM User,
        int ExpiresIn, string TokenType = "Bearer");

}
