namespace exam_system.Features.Identity.Login.ViewModels
{
    public sealed record UserInfoVM(Guid Id,
        string Email,
        string FullName,
        string Role);

}
