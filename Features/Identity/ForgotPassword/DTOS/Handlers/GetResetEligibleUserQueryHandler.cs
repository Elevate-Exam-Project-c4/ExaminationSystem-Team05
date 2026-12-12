using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Queries;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ForgotPassword.DTOS.Handlers
{
    public class GetResetEligibleUserQueryHandler(UserManager<ApplicationUser> userManager)
        : IRequestHandler<GetResetEligibleUserQuery, ApplicationUser?>
    {
        public async Task<ApplicationUser?> Handle(
            GetResetEligibleUserQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email.Trim());

            // not found, deleted, or email not confirmed -> not eligible
            if (user is null || user.IsDeleted || !user.EmailConfirmed)
                return null;

            return user;
        }
    }
}