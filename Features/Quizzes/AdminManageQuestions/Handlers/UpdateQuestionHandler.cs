using exam_system.Common.Exceptions;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class UpdateQuestionHandler : IRequestHandler<UpdateQuestion, Guid>
    {
        private readonly AppDbContext _context;

        public UpdateQuestionHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(UpdateQuestion request, CancellationToken cancellationToken)
        {
            var time = DateTime.UtcNow;
            var question = await _context.Questions.FirstOrDefaultAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);
            if (question == null)
            {
                throw new NotFoundException($"Question with ID {request.QuestionId} not found.");
            }
            question.Text = request.Text;
            question.Explanation = request.Explanation;
            question.UpdatedAt = time;

            await _context.SaveChangesAsync(cancellationToken);

            return question.Id;

        }
    }
}
