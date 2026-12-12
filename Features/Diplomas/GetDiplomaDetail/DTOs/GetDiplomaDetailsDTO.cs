using exam_system.Common.Enums;
using exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs
{
    //3. Show schedule, instructions, question count, availability,
    //enrollment, remaining attempts, best score and start/resume
    //eligibility; do not return question content before Start.

    public record GetDiplomaDetailsDTO(
        string Title,
        string? Description,
        bool IsEnrolled,
        List<DiplomaQuizDTO> Quizzes
    );

}
