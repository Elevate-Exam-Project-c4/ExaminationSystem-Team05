using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Handlers;

public class GetDiplomaDetailsHandler(IGenericRepository<Diploma> diplomaRepo): IRequestHandler<GetDiplomaDetailsQuery,RequestResponse<GetDiplomaDetailsDTO>>
{
    public async Task<RequestResponse<GetDiplomaDetailsDTO>> Handle(GetDiplomaDetailsQuery request,CancellationToken cancellationToken)
    {
        if (request.DiplomaId == Guid.Empty ||request.StudentId == Guid.Empty)
        return RequestResponse<GetDiplomaDetailsDTO>.Fail(StatusCodes.Status404NotFound);
        

        var now = DateTime.UtcNow;

        var diploma = await diplomaRepo.GetAll().Where(d =>d.Id == request.DiplomaId &&!d.IsDeleted &&d.Quizzes.Any(q =>!q.IsDeleted &&q.Status == QuizStatus.Published))
            .Select(d => new
            {
                d.Title,
                d.Description,
                IsEnrolled = d.Enrollments.Any(e =>e.StudentId == request.StudentId &&!e.IsDeleted),
                Quizzes = d.Quizzes.Where(q => !q.IsDeleted && q.Status == QuizStatus.Published)
                    .Select(q => new
                    {
                        q.Id,
                        q.Title,
                        q.Instructions,
                        q.StartDate,
                        q.EndDate,
                        q.DurationMinutes,
                        q.PassScore,
                        q.MaxAttempts,

                        QuestionCount = q.QuizQuestions.Count(c =>!c.IsDeleted),

                        AttemptCount = q.Attempts.Count(a =>!a.IsDeleted &&a.StudentId == request.StudentId &&(a.Status == AttemptStatus.Submitted ||a.Status == AttemptStatus.TimedOut)),

                        BestFinalizedScore = q.Attempts
                            .Where(a => !a.IsDeleted && a.StudentId == request.StudentId && (a.Status == AttemptStatus.Submitted ||  a.Status == AttemptStatus.TimedOut))
                            .Select(a => a.Score)
                            .Max(),
                        HasActiveAttempts = q.Attempts.Any(a =>!a.IsDeleted &&a.Status == AttemptStatus.InProgress)
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (diploma is null)
            return RequestResponse<GetDiplomaDetailsDTO>.Fail(StatusCodes.Status404NotFound);
        

        var quizzes = diploma.Quizzes
            .Select(q =>
            {
                var remainingAttempts = q.MaxAttempts.HasValue? Math.Max(0, q.MaxAttempts.Value - q.AttemptCount): (int?)null;
                var availability = CalculateAvailability(
                    q.StartDate,
                    q.EndDate,
                    q.HasActiveAttempts,
                    DateTime.UtcNow);
                var blockingReason = GetBlockingReason(availability, diploma.IsEnrolled,remainingAttempts, false, false);
                var canStart = blockingReason is null;

                return new DiplomaQuizDTO(
                    q.Id,
                    q.Title,
                    q.Instructions,
                    q.StartDate,
                    q.EndDate,
                    q.DurationMinutes,
                    q.QuestionCount,
                    q.PassScore,
                    q.BestFinalizedScore,
                    remainingAttempts,
                    availability,
                    canStart,
                    null,  
                    false, 
                    blockingReason
                );
            })
            .ToList();

        var dto = new GetDiplomaDetailsDTO(
            diploma.Title,
            diploma.Description,
            diploma.IsEnrolled,
            quizzes
        );

        return RequestResponse<GetDiplomaDetailsDTO>.Ok(dto);
    }

    #region HelperMethods

    private static QuizAvailability CalculateAvailability(DateTime startDate,DateTime endDate, bool hasActiveAttempts, DateTime now)
    {
        if (now < startDate)
            return QuizAvailability.Upcoming;

        if (now < endDate)
            return QuizAvailability.Available;

        if (hasActiveAttempts)
            return QuizAvailability.EntryClosed;

        return QuizAvailability.Finished;
    }

    private static QuizStartBlockReason? GetBlockingReason(QuizAvailability availability,bool isEnrolled,int? remainingAttempts,bool hasOtherActiveAttempt, bool canResume)
    {
        if (canResume)
            return null;

        if (availability == QuizAvailability.Upcoming)
            return QuizStartBlockReason.NotOpen;

        if (availability != QuizAvailability.Available)
            return QuizStartBlockReason.Closed;

        if (!isEnrolled)
            return QuizStartBlockReason.NotEnrolled;

        if (remainingAttempts == 0)
            return QuizStartBlockReason.AttemptsExhausted;

        if (hasOtherActiveAttempt)
            return QuizStartBlockReason.AnotherActiveAttempt;

        return null;
    }

    #endregion
}