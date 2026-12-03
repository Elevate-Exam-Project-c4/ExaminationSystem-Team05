using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Extensions
{
    public static class QuestionLockExtensions
    {
        public static Task<bool>IsLockedAsync(
            this IQueryable<Question>questions, Guid questionId, CancellationToken cancellationToken)
        {
             return questions.Where(q => q.Id == questionId)
                .AnyAsync(q => q.QuizQuestions.Any(QuizQuestions => !QuizQuestions.IsDeleted && 
                !QuizQuestions.Quiz.IsDeleted &&(QuizQuestions.Quiz.Status==QuizStatus.Published
                || QuizQuestions.Quiz.Attempts.Any(a=>!a.IsDeleted))), cancellationToken);
        }
    }
}
