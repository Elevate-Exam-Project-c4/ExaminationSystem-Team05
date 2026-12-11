using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Identity.RefreshToken.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.RefreshToken.Handlers;

public class GetUserProfileQueryHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<GetUserProfileQuery, RequestResponse<UserDto>>
{
    public async Task<RequestResponse<UserDto>> Handle(GetUserProfileQuery request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null || user.IsDeleted)
            return RefreshTokenErrors.Unauthorized<UserDto>();

        var role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        if (role is null)
            return RefreshTokenErrors.Unauthorized<UserDto>();

        return RequestResponse<UserDto>.Ok(
            new UserDto(user.Id, user.FullName, user.Email!, role));
    }
}