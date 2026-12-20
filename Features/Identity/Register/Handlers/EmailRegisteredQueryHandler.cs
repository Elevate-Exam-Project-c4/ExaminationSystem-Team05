using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Register.Handlers;

public class EmailRegisteredQueryHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<EmailRegisteredQuery , RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(EmailRegisteredQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        
        return RequestResponse<bool>.Ok(user != null);
    }
}