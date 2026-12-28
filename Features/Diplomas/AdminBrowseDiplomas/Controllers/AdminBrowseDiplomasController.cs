
using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.SharedDTO;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Controllers
{
    public class AdminBrowseDiplomasController(IMediator mediator) : AdminBaseController
    {

        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<AdminBrowseDiplomasViewModel>>>> GetAllDiplomas(
            [FromQuery] PaginationDTO pagination, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new AdminBrowseDiplomasQuery(pagination), cancellationToken);
            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<AdminBrowseDiplomasViewModel>.Fail(result.StatusCode, "Failed to retrieve diploma", result.Errors)
                    );
            }
            var response = PaginatedResult<AdminBrowseDiplomasViewModel>.Create(
                 [.. result.Data!.Items.Select(d => new AdminBrowseDiplomasViewModel(d.Id, d.Title, d.Description!))]
                , result.Data!.TotalCount, result.Data!.PageNumber, result.Data!.PageSize);

            return EndpointResponse<PaginatedResult<AdminBrowseDiplomasViewModel>>.Ok(response);
        }
    }
}