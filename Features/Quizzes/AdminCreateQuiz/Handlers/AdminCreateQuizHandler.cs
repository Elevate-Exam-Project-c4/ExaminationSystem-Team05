using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Handlers;

public class AdminCreateQuizHandler(
    IUnitOfWork unitOfWork,
    IGenericRepository<Quiz> quizRepo,
    IMediator mediator) : IRequestHandler<AdminCreateQuizCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        AdminCreateQuizCommand request,
        CancellationToken cancellationToken)
    {
        var data = request.AdminCreateQuizDTO;

        var diplomaResult = await mediator.Send(
            new AdminGetDiplomaDetailQuery(data.DiplomaId),
            cancellationToken);

        if (!diplomaResult.Success)
        {
            return RequestResponse<Guid>.Fail(
                StatusCodes.Status404NotFound,
                new Dictionary<string, string[]>
                {
                    { nameof(data.DiplomaId), ["Diploma not found or has been deleted."] }
                });
        }

        var quiz = new Quiz
        {
            DiplomaId = data.DiplomaId,
            Title = data.Title.Trim(),
            Instructions = data.Instructions?.Trim(),
            StartDate = data.StartDate!.Value,
            EndDate = data.EndDate!.Value,
            DurationMinutes = data.DurationMinutes,
            PassScore = data.PassScore ?? 60m,
            MaxAttempts = data.MaximumAttempts,
            Status = QuizStatus.Draft
        };

        await quizRepo.AddAsync(quiz, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<Guid>.Ok(quiz.Id, StatusCodes.Status201Created);
    }
}
