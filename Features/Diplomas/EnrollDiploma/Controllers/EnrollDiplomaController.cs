using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.EnrollDiploma.Controllers
{
    public class EnrollDiplomaController(IMediator mediator) : BaseController
    {
        [HttpPost("{diplomaId:guid}/enroll")]
        public async Task<ActionResult<EndpointResponse>> EnrollDiploma(
            Guid diplomaId, CancellationToken cancellationToken)
        {
            if (!User.TryGetUserId(out var studentId))
                return Unauthorized(EndpointResponse.Fail(StatusCodes.Status401Unauthorized, "Authentication required."));

            var result = await mediator.Send(new EnrollDiplomaCommand(diplomaId, studentId), cancellationToken);

            if (!result.Success)
                return StatusCode(result.StatusCode,EndpointResponse.Fail(result.StatusCode, "Enrollment failed", result.Errors));

            return StatusCode(result.StatusCode, EndpointResponse.Ok(result.StatusCode));
        }
    }
}