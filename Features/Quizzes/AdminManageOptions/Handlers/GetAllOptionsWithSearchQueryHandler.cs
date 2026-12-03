using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class GetAllOptionsWithSearchQueryHandler(IGenericRepository<Option> optionRepo): IRequestHandler<GetAllOptionsWithSearchQuery, RequestResponse<PaginatedResult<OptionDto>>>
    {
        private readonly IGenericRepository<Option> optionRepo = optionRepo;

        public async Task<RequestResponse<PaginatedResult<OptionDto>>> Handle(GetAllOptionsWithSearchQuery request, CancellationToken cancellationToken)
        {

            var SearchTerm = request.SearchTerm?.Trim();
            var Query =  optionRepo.GetAll().Where(option => !option.IsDeleted);

            if (!string.IsNullOrEmpty(SearchTerm))
            {
                Query = Query.Where(option => option.Text.Contains(SearchTerm));
            }

            

            var totalCount = await Query.CountAsync(cancellationToken);

            var offset = checked((int)(((long)request.PageNumber - 1) * request.PageSize));
            var options = await Query
                .OrderBy(option => option.Text)
                .ThenBy(option => option.Id)
                .Skip(offset)
                .Take(request.PageSize)
                .Select(option => new OptionDto
                {
                    Id=option.Id,
                    Text=option.Text
                }).ToListAsync(cancellationToken);

            var page = PaginatedResult<OptionDto>.Create(
                    items: options,
                    totalCount: totalCount,
                    pageNumber: request.PageNumber,
                    pageSize: request.PageSize);
            return RequestResponse<PaginatedResult<OptionDto>>.Ok(page);

        }
    }
}
