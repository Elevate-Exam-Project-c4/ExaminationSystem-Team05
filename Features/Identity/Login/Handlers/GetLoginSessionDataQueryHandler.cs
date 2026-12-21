using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Identity.Login.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Login.Handlers
{
    public class GetLoginSessionDataQueryHandler(UserManager<ApplicationUser> userManager)
        : IRequestHandler<GetLoginSessionDataQuery, RequestResponse<LoginSessionResult>>
    {
        public async Task<RequestResponse<LoginSessionResult>> Handle(
            GetLoginSessionDataQuery request, CancellationToken cancellationToken)
        {
            // get user
            var user = await userManager.FindByIdAsync(request.UserId.ToString());
            if (user is null)
                return RequestResponse<LoginSessionResult>.Fail(404,
                    new Dictionary<string, string[]>
                    {
                        ["User"] = ["User not found"]
                    });

            // get role
            var roles = await userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault();
            if (role is null)
                return RequestResponse<LoginSessionResult>.Fail(403,
                    new Dictionary<string, string[]>
                    {
                        ["Role"] = ["No role is assigned to this account"]
                    });

            return RequestResponse<LoginSessionResult>.Ok(
                new LoginSessionResult(user.Id, user.Email!, user.FullName, role));
        }
    }
}