
using exam_system.Features.BaseControllers;
using exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Controllers
{
    public class GetDiplomaDetailsController(IMediator mediator) : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<GetDiplomaDetailsViewModel>>> GetDiplomaDetails(Guid DiplomaId)
        {
            var result = await mediator.Send(new GetDiplomaDetailsOrchestrator(DiplomaId));

            if (!result.Success)
                return StatusCode(result.StatusCode,EndpointResponse<GetDiplomaDetailsViewModel>.Fail( result.StatusCode,"Failed to retrieve diploma",result.Errors));
            

            var data = result.Data;

            var dto = new GetDiplomaDetailsViewModel(data!.Title,data.Description,data.IsEnrolled,
                [.. data.Quizzes
                    .Select(s => new DiplomaQuizViewModel(
                        s.QuizId,
                        s.Title,
                        s.Instructions,
                        s.StartDate,
                        s.EndDate,
                        s.DurationMinutes,
                        s.QuestionCount,
                        s.PassScore,
                        s.BestFinalizedScore,
                        s.RemainingAttempts,
                        s.Availability,
                        s.CanStart,
                        s.CanResume,
                        s.BlockingReason
                    ))]
            );

            return EndpointResponse<GetDiplomaDetailsViewModel>.Ok(dto);
        }
    }
}
