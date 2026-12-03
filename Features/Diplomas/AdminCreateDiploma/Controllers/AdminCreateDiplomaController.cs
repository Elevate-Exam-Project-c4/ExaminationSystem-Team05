
using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Diplomas.AdminCreateDiploma.DTOs;
using exam_system.Features.Diplomas.AdminCreateDiploma.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Controllers
{
    public class AdminCreateDiplomaController(IMediator mediator) : AdminBaseController
    {

        [HttpPost]
        public async Task<ActionResult<EndpointResponse>> Create(AdminCreateDiplomaViewModel adminCreateDiplomaViewModel)
        {
            var dto = new AdminCreateDiplomaDTO(adminCreateDiplomaViewModel.Title,adminCreateDiplomaViewModel.Description);
            var result = await mediator.Send(new AdminCreateDiplomaCommand(dto));
            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<AdminCreateDiplomaViewModel>.Fail(result.StatusCode, "Failed to retrieve diploma", result.Errors)
                    );
            }
            return EndpointResponse.Ok();
        }
    }
}
