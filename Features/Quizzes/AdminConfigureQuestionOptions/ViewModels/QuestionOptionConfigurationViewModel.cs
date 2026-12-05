using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels
{
    public class QuestionOptionConfigurationViewModel
    {
        public Guid QuestionId { get; set; }
        public ICollection<QuestionOptionViewModel> Options { get; set; } = new List<QuestionOptionViewModel>();
    }
}
