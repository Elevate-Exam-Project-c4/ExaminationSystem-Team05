using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Handlers
{
    public class GetQuizReadinessDataQueryHandler(IGenericRepository<Quiz> quizRepository)
        : IRequestHandler<GetQuizReadinessDataQuery, Quiz?>
    {
        public async Task<Quiz?> Handle(GetQuizReadinessDataQuery request, CancellationToken cancellationToken)
        {
            return await quizRepository.GetAll()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(q => q.Id == request.QuizId && !q.IsDeleted)
                .Select(q => new Quiz
                {
                    Id = q.Id,
                    Title = q.Title,
                    Status = q.Status,
                    StartDate = q.StartDate,
                    EndDate = q.EndDate,
                    DurationMinutes = q.DurationMinutes,
                    PassScore = q.PassScore,
                    MaxAttempts = q.MaxAttempts,

                    QuizQuestions = q.QuizQuestions.Select(qq => new QuizQuestion
                    {
                        Id = qq.Id,
                        QuizId = qq.QuizId,
                        QuestionId = qq.QuestionId,
                        OrderIndex = qq.OrderIndex,
                        IsDeleted = qq.IsDeleted,

                        Question = new Question
                        {
                            Id = qq.Question.Id,
                            Text = qq.Question.Text,
                            IsDeleted = qq.Question.IsDeleted,

                            QuestionOptions = qq.Question.QuestionOptions.Select(qo => new QuestionOption
                            {
                                Id = qo.Id,
                                QuestionId = qo.QuestionId,
                                OptionId = qo.OptionId,
                                IsCorrect = qo.IsCorrect,

                                Option = new Option
                                {
                                    Id = qo.Option.Id,
                                    Text = qo.Option.Text,
                                    IsDeleted = qo.Option.IsDeleted
                                }
                            }).ToList()
                        }
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}