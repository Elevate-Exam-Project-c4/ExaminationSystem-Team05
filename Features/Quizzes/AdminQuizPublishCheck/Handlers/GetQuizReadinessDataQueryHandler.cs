using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Handlers
{
    public class GetQuizReadinessDataQueryHandler(IGenericRepository<Quiz> quizRepository)
        : IRequestHandler<GetQuizReadinessDataQuery, RequestResponse<QuizReadinessDataDto>>
    {
        public async Task<RequestResponse<QuizReadinessDataDto>> Handle(
            GetQuizReadinessDataQuery request, CancellationToken cancellationToken)
        {
            var dto = await quizRepository.GetAll()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(q => q.Id == request.QuizId && !q.IsDeleted)
                .Select(q => new QuizReadinessDataDto
                {
                    Id = q.Id,
                    Title = q.Title,
                    Status = q.Status,
                    StartDate = q.StartDate,
                    EndDate = q.EndDate,
                    DurationMinutes = q.DurationMinutes,
                    PassScore = q.PassScore,
                    MaxAttempts = q.MaxAttempts,

                    QuizQuestions = q.QuizQuestions.Select(qq => new QuizQuestionReadinessDto
                    {
                        Id = qq.Id,
                        QuizId = qq.QuizId,
                        QuestionId = qq.QuestionId,
                        OrderIndex = qq.OrderIndex,
                        IsDeleted = qq.IsDeleted,

                        Question = new QuestionReadinessDto
                        {
                            Id = qq.Question.Id,
                            Text = qq.Question.Text,
                            IsDeleted = qq.Question.IsDeleted,

                            QuestionOptions = qq.Question.QuestionOptions.Select(qo => new QuestionOptionReadinessDto
                            {
                                QuestionId = qo.QuestionId,
                                OptionId = qo.OptionId,
                                OrderIndex = qo.OrderIndex,
                                IsCorrect = qo.IsCorrect,
                                IsDeleted = qo.IsDeleted,

                                Option = new OptionReadinessDto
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

            if (dto is null)
                return RequestResponse<QuizReadinessDataDto>.Fail(404,
                    errors: new Dictionary<string, string[]>
                    {

                        ["QuizId"] = ["Quiz Not Found"],

                    });


            return RequestResponse<QuizReadinessDataDto>.Ok(dto) ;
        }
    }
}