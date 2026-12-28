using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class GetResetEligibleUserQueryHandler(UserManager<ApplicationUser> userManager)
        : IRequestHandler<GetResetEligibleUserQuery, RequestResponse<ResetEligibleUserDto?>>
    {
        public async Task<RequestResponse<ResetEligibleUserDto?>> Handle(
            GetResetEligibleUserQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email.Trim());

            // not found, deleted, or email not confirmed -> not eligible (still a successful read)
            if (user is null || user.IsDeleted || !user.EmailConfirmed)
                return RequestResponse<ResetEligibleUserDto?>.Ok(null);

            return RequestResponse<ResetEligibleUserDto?>.Ok(
                new ResetEligibleUserDto(user.Email!, user.FullName, user.Id));
        }
    }
}