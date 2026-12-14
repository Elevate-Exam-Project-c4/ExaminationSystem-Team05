using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Handlers;

public class AdminGetQuizDetailHandler(IGenericRepository<Quiz> quizRepo)
    : IRequestHandler<AdminGetQuizDetailQuery, RequestResponse<AdminQuizDetailDto>>
{
    public async Task<RequestResponse<AdminQuizDetailDto>> Handle(
        AdminGetQuizDetailQuery request,
        CancellationToken cancellationToken)
    {
        var dto = await quizRepo.GetAll()
            .AsNoTracking()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .Select(q => new AdminQuizDetailDto
            {
                QuizId = q.Id,
                DiplomaId = q.DiplomaId,
                Title = q.Title,
                Instructions = q.Instructions,
                StartDate = q.StartDate,
                EndDate = q.EndDate,
                DurationMinutes = q.DurationMinutes,
                PassScore = q.PassScore,
                MaximumAttempts = q.MaxAttempts
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return RequestResponse<AdminQuizDetailDto>.Fail(
                StatusCodes.Status404NotFound,
                new Dictionary<string, string[]>
                {
                    { nameof(request.QuizId), ["Quiz not found or has been deleted."] }
                });
        }

        return RequestResponse<AdminQuizDetailDto>.Ok(dto);
    }
}
