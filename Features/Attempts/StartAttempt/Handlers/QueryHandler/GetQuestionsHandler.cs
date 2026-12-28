using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.QueryHandler
{
    public class GetQuestionsHandler(IGenericRepository<QuizQuestion> repo)
    : IRequestHandler<GetQuestionsSnapshotQuery, List<QuestionDto>>
    {
        public async Task<List<QuestionDto>> Handle(GetQuestionsSnapshotQuery r, CancellationToken ct) =>
            await repo.GetAll()
                .Where(qq => qq.QuizId == r.QuizId && !qq.IsDeleted && !qq.Question.IsDeleted)
                .Select(qq => new QuestionDto(
                    qq.QuestionId, qq.Question.Text, qq.Question.Explanation,
                    qq.Question.QuestionOptions
                        .Where(o => !o.IsDeleted)
                        .Select(o => new OptionDto(o.OptionId, o.Option.Text, o.IsCorrect))
                        .ToList()
                    )
                )
                .ToListAsync(ct);
    }
}
