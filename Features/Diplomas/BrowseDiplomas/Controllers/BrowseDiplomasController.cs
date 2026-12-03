using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.AdminCreateDiploma.ViewModels;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using exam_system.Features.Diplomas.BrowseDiplomas.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.SharedDTO;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Controllers
{
    public class BrowseDiplomasController(IMediator mediator) : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<BrowseDiplomasViewModel>>>> GetAll([FromQuery] PaginationDTO request)
        {
            var dto = new PaginationDTO(request.PageIndex, request.PageSize);
            var result = await mediator.Send(new BrowseDiplomasQuery(dto));

            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<PaginatedResult<BrowseDiplomasViewModel>>.Fail(result.StatusCode, "Failed to retrieve diploma", result.Errors)
                    );
            }


            var items = result.Data!.Items
                .Select(d =>
                new BrowseDiplomasViewModel(d.Id,d.Title, d.Description, d.PublishedQuizCount, d.AttemptedQuizCount,d.PassedQuizCount,d.IsCompleted))
                .ToList();
            var viewModel = PaginatedResult<BrowseDiplomasViewModel>.Create(
                items, result.Data!.TotalCount, result.Data!.PageNumber, result.Data!.PageSize);

            return EndpointResponse<PaginatedResult<BrowseDiplomasViewModel>>.Ok(viewModel);
        }
    }
}