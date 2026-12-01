using exam_system.Features.AdminController;
using exam_system.Features.Diplomas.AdminCreateDiploma.DTOs;
using exam_system.Features.Diplomas.AdminCreateDiploma.Queries;
using exam_system.Features.Diplomas.AdminCreateDiploma.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Controllers
{

    public class AdminCreateDiplomaController(IMediator mediator) : AdminBaseController
    {

        [HttpPost]
        public async Task<ActionResult<EndpointResponse>> Create(AdminCreateDiplomaViewModel adminCreateDiplomaViewModel)
        {
            var dto = new AdminCreateDiplomaDTO(adminCreateDiplomaViewModel.Title,adminCreateDiplomaViewModel.Description);
            var result = await mediator.Send(new AdminCreateDiplomaQuery(dto));
            if (!result.Success)
                return EndpointResponse.Fail(StatusCodes.Status400BadRequest,"Failed",result.Errors);
            return EndpointResponse.Ok();
        }
    }
}
