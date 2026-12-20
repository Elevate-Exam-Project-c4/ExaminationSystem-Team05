using exam_system.Common.Enums;
using exam_system.Features.Analytics.SearchAttempts.Queries;
using exam_system.Features.Analytics.SearchAttempts.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.SearchAttempts.Controllers;

[Route("api/admin/attempts")]
[ApiController]
[Authorize(Roles = "Admin")]
public class SearchAttemptsController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<EndpointResponse<PaginatedResult<AdminAttemptSearchViewModel>>>> SearchAttempts(
        [FromQuery] Guid? quizId,
        [FromQuery] Guid? studentId,
        [FromQuery] AttemptStatus? status,
        [FromQuery] string sortDirection = "desc",
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new SearchAttemptsQuery(
            quizId,
            studentId,
            status,
            sortDirection,
            pageNumber,
            pageSize);

        var response = await _mediator.Send(query, cancellationToken);

        if (!response.Success)
        {
            return StatusCode(
                response.StatusCode,
                EndpointResponse<PaginatedResult<AdminAttemptSearchViewModel>>.Fail(
                    response.StatusCode,
                    response.StatusCode == StatusCodes.Status400BadRequest
                        ? "Invalid search parameters."
                        : "Failed to search attempts.",
                    response.Errors));
        }

        var data = response.Data!;
        var items = data.Items
            .Select(a => new AdminAttemptSearchViewModel
            {
                AttemptId = a.AttemptId,
                QuizId = a.QuizId,
                QuizTitle = a.QuizTitle,
                StudentId = a.StudentId,
                Status = a.Status,
                StartTime = a.StartTime,
                Deadline = a.Deadline,
                SubmittedAt = a.SubmittedAt,
                Score = a.Score,
                Passed = a.Passed
            })
            .ToList();

        var viewModelResult = PaginatedResult<AdminAttemptSearchViewModel>.Create(
            items,
            data.TotalCount,
            data.PageNumber,
            data.PageSize);

        return Ok(EndpointResponse<PaginatedResult<AdminAttemptSearchViewModel>>.Ok(
            viewModelResult,
            StatusCodes.Status200OK,
            "Attempts retrieved successfully."));
    }
}
