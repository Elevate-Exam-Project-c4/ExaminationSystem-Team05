namespace exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels
{
    public record GetDiplomaDetailsViewModel(string Title,
        string? Description,
        bool IsEnrolled,
        List<DiplomaQuizViewModel> Quizzes);
}
