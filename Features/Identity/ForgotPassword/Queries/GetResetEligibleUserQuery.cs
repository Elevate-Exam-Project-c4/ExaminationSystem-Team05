using exam_system.Domain.Entities.Identity;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Queries
{
    public sealed record GetResetEligibleUserQuery(string Email) : IRequest<ApplicationUser?>;

}
