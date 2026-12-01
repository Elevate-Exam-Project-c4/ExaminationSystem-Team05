using exam_system.Common.Exceptions;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class DeleteQuestionHandler : IRequestHandler<DeleteQuestion, Guid>
    {
        private readonly AppDbContext _context;

        public DeleteQuestionHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(DeleteQuestion request, CancellationToken cancellationToken)
        {
            var time = DateTime.UtcNow;
            var question = await _context.Questions.FirstOrDefaultAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);
            if (question == null)
            {
                throw new NotFoundException($"Question with ID {request.QuestionId} not found.");
            }
            question.IsDeleted = true;
            question.DeletedAt = time;
            question.UpdatedAt = time;

            await _context.SaveChangesAsync(cancellationToken);
            return question.Id;
        }
    }
}
