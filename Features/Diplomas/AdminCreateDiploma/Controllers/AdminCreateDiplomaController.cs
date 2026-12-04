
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
        public async Task<ActionResult<EndpointResponse<Guid>>> Create(AdminCreateDiplomaViewModel adminCreateDiplomaViewModel, CancellationToken cancellationToken)
        {
            var dto = new AdminCreateDiplomaDTO(adminCreateDiplomaViewModel.Title,adminCreateDiplomaViewModel.Description);
            var result = await mediator.Send(new AdminCreateDiplomaCommand(dto), cancellationToken);
            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<Guid>.Fail(result.StatusCode, "Failed to create diploma", result.Errors)
                    );
            }
            return StatusCode(result.StatusCode, EndpointResponse<Guid>.Ok(result.Data, result.StatusCode, "Diploma created."));
        }
    }
}
