using exam_system.Features.Identity.GetCurrentUser.Queries;
using exam_system.Features.Shared;
using MediatR;
using System.Security.Claims;

namespace exam_system.Features.Identity.GetCurrentUser.Handlers
{
    public class GetCurrentUserIdHandler : IRequestHandler<GetCurrentUserIdQuery, RequestResponse<Guid>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public GetCurrentUserIdHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public Task<RequestResponse<Guid>> Handle(GetCurrentUserIdQuery request, CancellationToken cancellationToken)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
            {
                IDictionary<string, string[]> unauthenticatedErrors = new Dictionary<string, string[]>
                {
                    {
                        "Unauthorized",
                        ["User is not authenticated."]
                    }
                };

                return Task.FromResult(
                    RequestResponse<Guid>.Fail(
                        StatusCodes.Status401Unauthorized,
                        unauthenticatedErrors
                    )
                );
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out var studentId))
            {
                IDictionary<string, string[]> errors = new Dictionary<string, string[]>
        {
            {
                "Unauthorized",
                ["Current user ID could not be identified."]
            }
        };

                return Task.FromResult(
                    RequestResponse<Guid>.Fail(
                        StatusCodes.Status401Unauthorized,
                        errors
                    )
                );
            }

            return Task.FromResult(
                RequestResponse<Guid>.Ok(studentId));
        }
    }
}
