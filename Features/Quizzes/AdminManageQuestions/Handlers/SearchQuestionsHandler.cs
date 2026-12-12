using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Quizzes.AdminManageQuestions.Extensions;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class SearchQuestionsHandler(IGenericRepository<Question> questionRepo)
        : IRequestHandler<SearchQuestions, RequestResponse<PagedResultDto<QuestionDto>>>
    {
        public async Task<RequestResponse<PagedResultDto<QuestionDto>>> Handle(
            SearchQuestions request, CancellationToken cancellationToken)
        {
            var query = questionRepo.GetAll().Where(q => !q.IsDeleted);
            var offset = checked((int)(((long)request.page - 1) * request.pageSize));

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(q =>
                    q.Text.Contains(search) ||
                    (q.Explanation != null && q.Explanation.Contains(search)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(q => q.CreatedAt)
                .ThenBy(q => q.Id)
                .Skip(offset)
                .Take(request.pageSize)
                .Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Explanation = q.Explanation,
                    CreatedAt = q.CreatedAt,
                    UpdatedAt = q.UpdatedAt,
                    UsageCount = q.QuizQuestions.Count(link => !link.IsDeleted && !link.Quiz.IsDeleted),
                    OptionFacts = q.QuestionOptions
                        .Where(o => !o.IsDeleted)
                        .Select(o => new QuestionOptionFact
                        {
                            OptionId = o.OptionId,
                            OptionIsDeleted = o.Option.IsDeleted,
                            Text = o.Option.Text,
                            OrderIndex = o.OrderIndex,
                            IsCorrect = o.IsCorrect
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            foreach (var item in items)
            {
                item.IsConfigured = QuestionConfigurationRule.IsConfigured(item.OptionFacts);
            }

            return RequestResponse<PagedResultDto<QuestionDto>>.Ok(
                new PagedResultDto<QuestionDto>(items, totalCount, request.page, request.pageSize));
        }
    }

}

