using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class CreateQuestionHandler : IRequestHandler<CreateQuestion, RequestResponse<Guid>>
    {
        private readonly AppDbContext _context;

        public CreateQuestionHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RequestResponse<Guid>> Handle(CreateQuestion request, CancellationToken cancellationToken)
        {
            var time = DateTime.UtcNow;

            var question = new Question
            {
                Id = Guid.NewGuid(),
                Text = request.Text,
                Explanation = request.Explanation,
                CreatedAt = time,
                UpdatedAt = time,
                IsDeleted = false
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync(cancellationToken);

            return RequestResponse<Guid>.Ok(question.Id, 201);
        }

    }
}

