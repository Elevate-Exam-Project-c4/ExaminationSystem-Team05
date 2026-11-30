using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Queries
{
    public record GetAllOptionsWithSearchQuery(string? SearchTerm, int PageNumber,int PageSize) : IRequest<RequestResponse<PaginatedResult<OptionDto>>>;
    
}
