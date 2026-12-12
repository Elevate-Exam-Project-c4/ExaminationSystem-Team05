using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Queries;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class GetResetEligibleUserQueryHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<GetResetEligibleUserQuery, ApplicationUser?>
    {
        public async Task<ApplicationUser?> Handle(GetResetEligibleUserQuery request, CancellationToken cancellationToken)
        {
           var user = await userManager.FindByEmailAsync(request.Email.Trim());
           return user is { EmailConfirmed : true } ? user : null;

        }
    }
}
