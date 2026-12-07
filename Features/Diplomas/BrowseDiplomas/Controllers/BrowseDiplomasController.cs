using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.BrowseDiplomas.Orchestrators;
using exam_system.Features.Diplomas.BrowseDiplomas.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.SharedDTO;
using MediatR;

using exam_system.Features.Shared.Extensions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Controllers
{
    public class BrowseDiplomasController(IMediator mediator) : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<BrowseDiplomasViewModel>>>> GetAll([FromQuery] PaginationDTO request, CancellationToken cancellationToken)
        {

            if (!User.TryGetUserId(out var studentId)) return Unauthorized(EndpointResponse.Fail(401, "Invalid student identity."));
            var result = await mediator.Send(new BrowseDiplomasQuery(studentId, request.PageIndex, request.PageSize), cancellationToken);


            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    EndpointResponse<PaginatedResult<BrowseDiplomasViewModel>>.Fail(
                        result.StatusCode, "Failed to retrieve diplomas", result.Errors));
            }

            var items = result.Data!.Items
                .Select(d => new BrowseDiplomasViewModel(
                    d.Id,
                    d.Title,
                    d.Description,
                    d.PublishedQuizCount,
                    d.AttemptedQuizCount,
                    d.PassedQuizCount,
                    d.IsCompleted,
                    d.IsEnrolled
                    ))
                .ToList();

            var viewModel = PaginatedResult<BrowseDiplomasViewModel>.Create(
                items, result.Data.TotalCount, result.Data.PageNumber, result.Data.PageSize);

            return EndpointResponse<PaginatedResult<BrowseDiplomasViewModel>>.Ok(viewModel);
        }
    }
}
