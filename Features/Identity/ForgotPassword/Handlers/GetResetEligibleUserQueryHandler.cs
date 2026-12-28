using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.DTOS;
using exam_system.Features.Identity.ForgotPassword.Queries;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class GetResetEligibleUserQueryHandler(UserManager<ApplicationUser> userManager)
        : IRequestHandler<GetResetEligibleUserQuery, ResetEligibleUserDto?>
    {
        public async Task<ResetEligibleUserDto?> Handle(
            GetResetEligibleUserQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email.Trim());

            // not found, deleted, or email not confirmed -> not eligible
            if (user is null || user.IsDeleted || !user.EmailConfirmed)
                return null;

            return new ResetEligibleUserDto(user.Email!, user.FullName, user.Id);
        }
    }
}