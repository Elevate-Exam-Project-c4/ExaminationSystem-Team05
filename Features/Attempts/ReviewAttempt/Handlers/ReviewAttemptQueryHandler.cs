using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.ReviewAttempt.Dtos;
using exam_system.Features.Attempts.ReviewAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ReviewAttempt.Handlers
{
    public class ReviewAttemptQueryHandler(IGenericRepository<QuizAttempt> quizAttemptRepo) : IRequestHandler<ReviewAttemptQuery, RequestResponse<ReviewAttemptDto>>
    {
        private readonly IGenericRepository<QuizAttempt> quizAttemptRepo = quizAttemptRepo;

        public async Task<RequestResponse<ReviewAttemptDto>> Handle(ReviewAttemptQuery request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var quizAttempt = await quizAttemptRepo.GetAll()
                .Where(qa => !qa.IsDeleted && qa.Id == request.AttemptId
                && qa.StudentId == request.StudentId)
                .Select(qa => new
                {
                    qa.Id,
                    qa.Status,
                    qa.Deadline,
                    Questions = qa.Questions
                    .OrderBy(q => q.OrderIndex)
                    .Select(q => new
                    {
                        q.OrderIndex,
                        IsAnswered = qa.Answers
                        .Any(answer => answer.QuestionId == q.QuestionId
                        && answer.SelectedOptionId != null)
                    }).ToList()
                }).FirstOrDefaultAsync(cancellationToken);

            if (quizAttempt==null)
            {
                return RequestResponse<ReviewAttemptDto>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = new[] { "Attempt was not found" }
                });
            }
            if(quizAttempt.Status != AttemptStatus.InProgress || quizAttempt.Deadline <= now)
            {
                return RequestResponse<ReviewAttemptDto>.Fail(400, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = new[] { "Attempt is not available for review" }
                });
            }

            var Questions = quizAttempt.Questions
                .Select(q => new ReviewQuestionStatusDto(
                    QuestionNumber: q.OrderIndex + 1,
                    IsAnswered: q.IsAnswered))
                .ToList();

            var answeredCount = Questions.Count(q => q.IsAnswered);
            var totalQuestions = Questions.Count();

            var result = new ReviewAttemptDto
                (AttemptId:quizAttempt.Id,
                TotalQuestions: totalQuestions,
                AnsweredCount : answeredCount,
                UnansweredCount : totalQuestions - answeredCount,
                Questions: Questions
                );

            return RequestResponse<ReviewAttemptDto>.Ok(result);
        }
    }
}
