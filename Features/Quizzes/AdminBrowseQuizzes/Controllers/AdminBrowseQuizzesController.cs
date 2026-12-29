using exam_system.Common.Enums;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Controllers;

[ApiController]
[Route("api/admin/quizzes")]
[Authorize(Roles = "Admin")]
public sealed class AdminBrowseQuizzesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<EndpointResponse<PaginatedResult<AdminQuizListItemViewModel>>>> Browse(
        CancellationToken cancellationToken,
        [FromQuery] Guid? diplomaId = null,
        [FromQuery] QuizStatus? status = null,
        [FromQuery] string? searchTerm = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await mediator.Send(
            new AdminBrowseQuizzesQuery(diplomaId, status, searchTerm, pageNumber, pageSize), cancellationToken);

        if (!result.Success || result.Data is not { } page)
        {
            var statusCode = result.Success ? 500 : result.StatusCode;
            return StatusCode(statusCode, EndpointResponse<PaginatedResult<AdminQuizListItemViewModel>>.Fail(
                statusCode, "Cannot retrieve quizzes.", result.Errors));
        }

        var items = page.Items.Select(q => new AdminQuizListItemViewModel(
            q.QuizId, q.Title, q.DiplomaId, q.DiplomaTitle, q.Status.ToString(),
            DateTime.SpecifyKind(q.StartDate, DateTimeKind.Utc),
            DateTime.SpecifyKind(q.EndDate, DateTimeKind.Utc), q.DurationMinutes)).ToList();

        var response = PaginatedResult<AdminQuizListItemViewModel>.Create(
            items, page.TotalCount, page.PageNumber, page.PageSize);

        return Ok(EndpointResponse<PaginatedResult<AdminQuizListItemViewModel>>.Ok(response));
    }
}
