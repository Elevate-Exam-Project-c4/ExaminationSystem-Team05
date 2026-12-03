using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.AdminCreateDiploma.ViewModels;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Diplomas.AdminUpdateDiploma.DTOs;
using exam_system.Features.Diplomas.AdminUpdateDiploma.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Controllers
{
    public class AdminUpdateDiplomaController(IMediator mediator) : AdminBaseController
    {
    
        [HttpPut]
        public async Task<ActionResult<EndpointResponse>> Update(AdminUpdateDiplomaViewModel adminUpdateDiplomaViewModel)
        {
            var dto = new AdminUpdateDiplomaDTO(adminUpdateDiplomaViewModel.Title,adminUpdateDiplomaViewModel.Description,adminUpdateDiplomaViewModel.DiplomaId);
            var result = await mediator.Send(new AdminUpdateDiplomaCommand(dto));
            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<AdminUpdateDiplomaViewModel>.Fail(result.StatusCode, "Failed to retrieve diploma", result.Errors)
                    );
            }
            return EndpointResponse.Ok();
        }
    }
}
