using exam_system.Common.Enums;
using exam_system.Domain.Constants;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ResendVerificationOtp.DTOS;
using exam_system.Features.Identity.ResendVerificationOtp.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ResendVerificationOtp.Handlers
{
    public class FindPendingUserHandler(UserManager<ApplicationUser> userManager)
        : IRequestHandler<FindPendingUserQuery, RequestResponse<PendingUserDto>>
    {
        public async Task<RequestResponse<PendingUserDto>> Handle(
       FindPendingUserQuery q, CancellationToken ct)
        {
            var user = await userManager.FindByEmailAsync(q.Email);

            if (user is null
                || user.IsDeleted
                || user.EmailConfirmed
                || user.AccountStatus != AccountStatus.Pending
                || !await userManager.IsInRoleAsync(user, AppRoles.Student))
            {
  
                return RequestResponse<PendingUserDto>.Fail(404,
                    new Dictionary<string, string[]>());
            }

            return RequestResponse<PendingUserDto>.Ok(new PendingUserDto(
                user.Email!,
                user.FullName!,
                user.NormalizedEmail!
            ));
        }
    }
}
