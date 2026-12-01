using exam_system.Features.AdminController;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.ViewModels;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Controllers
{
    public class AdminGetDiplomaDetailController(IMediator mediator) : AdminBaseController
    {
        [HttpGet("{DiplimaId}")]
        public async Task<ActionResult<EndpointResponse<AdminGetDiplomaDetailViewModel>>> GetById(Guid DiplimaId)
        {
            var result = await mediator.Send(new AdminGetDiplomaDetailQuery(DiplimaId));
            if (!result.Success)
            {
                return EndpointResponse<AdminGetDiplomaDetailViewModel>.Fail(result.StatusCode, "Internal Error Occured",
                    result.Errors);
            }
            var dto = new AdminGetDiplomaDetailViewModel(result.Data!.Title, result.Data.Description);
            return EndpointResponse<AdminGetDiplomaDetailViewModel>.Ok(dto);
        }
    }
}
