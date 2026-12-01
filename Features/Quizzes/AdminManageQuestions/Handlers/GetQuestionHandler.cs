using exam_system.Common.Exceptions;
using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class GetQuestionHandler : IRequestHandler<GetQuestion, QuestionDto>
    {
        private readonly AppDbContext _context;
        public GetQuestionHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<QuestionDto> Handle(GetQuestion request, CancellationToken cancellationToken)
        {
            var question = await _context.Questions
                .Where(q => q.Id == request.QuestionId && !q.IsDeleted )
                .Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Explanation = q.Explanation,
                    CreatedAt = q.CreatedAt,
                    UpdatedAt = q.UpdatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
            if(question == null)
            {
                throw new NotFoundException($"Question with ID {request.QuestionId} not found.");
            }
            return question;
        }
    }
}
