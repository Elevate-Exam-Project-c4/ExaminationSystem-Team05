using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Quizzes.AdminManageOptions.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageOptions.Controllers
{
    [ApiController]
    [Route("api/admin/options")]
    //[Authorize(Roles = "Admin")]
    public class AdminManageOptionsController(IMediator mediator):ControllerBase
    {
        
        private readonly IMediator mediator = mediator;


        [HttpPost]
        public async Task<ActionResult<EndpointResponse<Guid>>> CreateOption(CreateOptionCommand command)
        {
            var result = await mediator.Send(command);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, EndpointResponse<Guid>.
                    Fail(result.StatusCode, "Failed to Create Option", result.Errors));
            }
            return StatusCode(result.StatusCode,EndpointResponse<Guid>.Ok(result.Data, result.StatusCode));
        }



        [HttpGet("{id:guid}")]
        public async Task<ActionResult<EndpointResponse<OptionViewModel>>> GetOptionById(Guid id)
        {
            var result = await mediator.Send(new GetOptionByIdQuery(id));
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, EndpointResponse<OptionViewModel>.
                    Fail(result.StatusCode, "Failed to Retrieve Option", result.Errors));
            }
            var OptionVm = new OptionViewModel
            {
                Id = result.Data.Id,
                Text = result.Data.Text
            };
            return StatusCode(result.StatusCode, EndpointResponse<OptionViewModel>.Ok(OptionVm,result.StatusCode,"Success"));
        }

        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<OptionViewModel>>>> GetAllOptionsWithSearch
            (string? SearchTerm=null,int PageNumber=1,int PageSize=20)
        {
            var result = await mediator.Send(new GetAllOptionsWithSearchQuery(SearchTerm, PageNumber, PageSize));
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, EndpointResponse<PaginatedResult<OptionViewModel>>.
                    Fail(result.StatusCode, "Failed to Retrieve Options", result.Errors));
            }
            var page = result.Data!;

            var items = page.Items
                .Select(option => new OptionViewModel
                {
                    Id = option.Id,
                    Text = option.Text
                })
                .ToList();

            var responsePage = PaginatedResult<OptionViewModel>.Create(
                items, page.TotalCount, page.PageNumber, page.PageSize);


            return StatusCode(result.StatusCode, EndpointResponse<PaginatedResult<OptionViewModel>>.Ok(responsePage,result.StatusCode, "Success"));


        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<EndpointResponse<bool>>> DeleteOption(Guid id)
        {
            var result = await mediator.Send(new DeleteOptionCommand(id));
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, EndpointResponse<bool>.
                    Fail(result.StatusCode, "Failed to Delete Option", result.Errors));
            }
            return StatusCode(
                result.StatusCode,
                EndpointResponse.Ok(result.StatusCode, "Option deleted successfully"));

        }
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<EndpointResponse<OptionViewModel>>> UpdateOption([FromRoute] Guid id,
            [FromBody] UpdateOptionRequest request)
        {
            var result = await mediator.Send(new UpdateOptionCommand(id, request.OptionText));
            if(!result.Success)
            {
                return StatusCode(result.StatusCode, EndpointResponse<OptionViewModel>.
                   Fail(result.StatusCode, "Failed to Update Option", result.Errors));
            }
            var OptionVm = new OptionViewModel
            {
                Id = result.Data.Id,
                Text = result.Data.Text
            };
            return StatusCode(result.StatusCode, EndpointResponse<OptionViewModel>.Ok(OptionVm, result.StatusCode, "Option Updated Successfully"));

        }
    }
}
