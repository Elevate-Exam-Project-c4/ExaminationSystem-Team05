using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Shared;
using Microsoft.EntityFrameworkCore;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers
{
    public class ViewQuizQuestionsQueryHandler(IGenericRepository<Quiz> quizRepo)
       : IRequestHandler<ViewQuizQuestionsQuery, RequestResponse<QuizQuestionConfigurationDto>>
    {
        public async Task<RequestResponse<QuizQuestionConfigurationDto>> Handle(
            ViewQuizQuestionsQuery request, CancellationToken cancellationToken)
        {
            var result = await quizRepo.GetAll()
                .Where(q => q.Id == request.QuizId && !q.IsDeleted)
                .Select(q => new QuizQuestionConfigurationDto
                {
                    QuizId = q.Id,
                    Questions = q.QuizQuestions
                        .Where(l => !l.IsDeleted)
                        .OrderBy(l => l.OrderIndex)
                        .Select(l => new QuizQuestionDto
                        {
                            QuestionId = l.QuestionId,
                            QuestionText = l.Question.Text,
                            OrderIndex = l.OrderIndex
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (result is null)
            {
                return RequestResponse<QuizQuestionConfigurationDto>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.QuizId)] = ["Quiz not found."]
                });
            }

            return RequestResponse<QuizQuestionConfigurationDto>.Ok(result);
        }
    }
}
