using exam_system.Features.AdminController;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Controllers
{

    public class AdminBrowseDiplomasController(IMediator mediator) : AdminBaseController
    {

        [HttpGet]
        public async Task<ActionResult<EndpointResponse<IEnumerable<AdminBrowseDiplomasViewModel>>>>GetAllDiplomas()
        {
            var result = await mediator.Send(new AdminBrowseDiplomasQuery());
            if (!result.Success)
            {
                return EndpointResponse<IEnumerable<AdminBrowseDiplomasViewModel>>.Fail(result.StatusCode,"Internal Error Occured",
                    result.Errors);
            }
            var dto = result.Data!.Select(s => new AdminBrowseDiplomasViewModel(s.Title, s.Description));
            return EndpointResponse<IEnumerable<AdminBrowseDiplomasViewModel>>.Ok(dto);
        }
    }
}
