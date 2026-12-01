using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Queries
{
    public class SearchQuestions : IRequest<List<QuestionDto>>
    {
        public string? Search { get; set; }

        public SearchQuestions(string? search = null)
        {
            Search = search;
        }
    }
}
