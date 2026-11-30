using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class CreateQuestionHandler : IRequestHandler<CreateQuestion, Guid>
    {
        public Task<Guid> Handle(CreateQuestion request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
