using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.AdminUpdateDiploma.ViewModels;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.EnrollDiploma.Controllers
{
    public class EnrollDiplomaController(IMediator mediator) : BaseController
    {
        [HttpPost]
        public async Task<ActionResult<EndpointResponse>> EnrollDiploma([FromQuery]Guid StudentId, [FromQuery]Guid DiplomaId)
        {
            var result = await mediator.Send(new EnrollDiplomaCommand(DiplomaId,StudentId));
            if (!result.Success)
                return StatusCode( result.StatusCode,EndpointResponse.Fail(result.StatusCode, "Failed to retrieve diploma", result.Errors));
            return EndpointResponse.Ok();
        }
    }
}
