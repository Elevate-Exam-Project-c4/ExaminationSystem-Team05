using exam_system.Common.Exceptions;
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
    public class GetQuestionHandler(IGenericRepository<Question> questionRepo)
       : IRequestHandler<GetQuestion, RequestResponse<QuestionDto>>
    {
        public async Task<RequestResponse<QuestionDto>> Handle(
            GetQuestion request, CancellationToken cancellationToken)
        {
            var question = await questionRepo.GetAll()
                .Where(q => q.Id == request.QuestionId && !q.IsDeleted)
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
                .FirstOrDefaultAsync(cancellationToken);

            if (question is null)
            {
                return RequestResponse<QuestionDto>.Fail(404, new Dictionary<string, string[]>
                {
                    ["QuestionId"] = new[] { $"Question with ID {request.QuestionId} not found." }
                });
            }

            question.IsConfigured = QuestionConfigurationRule.IsConfigured(question.OptionFacts);

            return RequestResponse<QuestionDto>.Ok(question);
        }
    }
}
