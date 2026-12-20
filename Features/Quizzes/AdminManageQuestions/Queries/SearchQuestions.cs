using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Queries
{
    public record SearchQuestions(string? Search= null, int page = 1, int pageSize = 5)
         : IRequest<RequestResponse<PagedResultDto<QuestionDto>>>;
}
    