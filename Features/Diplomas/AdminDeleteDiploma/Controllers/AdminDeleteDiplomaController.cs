using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.AdminCreateDiploma.ViewModels;
using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Diplomas.AdminUpdateDiploma.DTOs;
using exam_system.Features.Diplomas.AdminUpdateDiploma.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Controllers
{

    public class AdminDeleteDiplomaController(IMediator mediator) : AdminBaseController
    {
        [HttpDelete("{DiplomaId}")]
        public async Task<ActionResult<EndpointResponse>> Delete(Guid DiplomaId)
        {
            var result = await mediator.Send(new AdminDeleteDiplomaCommand(DiplomaId));
            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse.Fail(result.StatusCode, "Failed to retrieve diploma", result.Errors)
                    );
            }
            return EndpointResponse.Ok();
        }
    }
}
