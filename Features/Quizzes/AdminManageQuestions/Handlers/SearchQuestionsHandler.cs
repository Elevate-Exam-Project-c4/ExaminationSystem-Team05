using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class SearchQuestionsHandler : IRequestHandler<SearchQuestions, List<QuestionDto>>
    {
        private readonly AppDbContext _context;
        public SearchQuestionsHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<QuestionDto>> Handle(SearchQuestions request, CancellationToken cancellationToken)
        {
            var query = _context.Questions.Where(q => !q.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(q =>
                    q.Text.Contains(search) ||
                    (q.Explanation != null && q.Explanation.Contains(search)));
            }

            return await query
                .OrderByDescending(q => q.CreatedAt)
                .Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Explanation = q.Explanation,
                    CreatedAt = q.CreatedAt,
                    UpdatedAt = q.UpdatedAt
                })
                .ToListAsync(cancellationToken);
        }
    }

}

