using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators
{
    public class AdminManageQuestionsOrchestrator
    {
        private readonly IMediator _mediator;

        public AdminManageQuestionsOrchestrator(IMediator mediator)
        {
            _mediator = mediator;
        }

        // 1. Create
        public async Task<RequestResponse<Guid>> CreateQuestionAsync(CreateQuestionDto dto, CancellationToken cancellationToken)
        {
            var command = new CreateQuestion
            {
                Text = dto.Text,
                Explanation = dto.Explanation
            };
            return await _mediator.Send(command, cancellationToken);
        }

        // 2. Update
        public async Task<RequestResponse> UpdateQuestionAsync(Guid questionId, UpdateQuestionDto dto, CancellationToken cancellationToken = default)
        {
            var command = new UpdateQuestion
            {
                QuestionId = questionId,
                Text = dto.Text,
                Explanation = dto.Explanation
            };
            return await _mediator.Send(command, cancellationToken);
        }

        // 3. Delete
        public async Task<RequestResponse> DeleteQuestionAsync(Guid questionId, CancellationToken cancellationToken = default)
        {
            var command = new DeleteQuestion
            {
                QuestionId = questionId
            };
            return await _mediator.Send(command, cancellationToken);
        }

        // 4. Search
        public async Task<List<QuestionDto>> SearchQuestionsAsync(string? search, CancellationToken cancellationToken = default)
        {
            var query = new SearchQuestions(search);
            return await _mediator.Send(query, cancellationToken);
        }

        // 5. Search by ID
        public async Task<QuestionDto> GetQuestionAsync(Guid questionId, CancellationToken cancellationToken = default)
        {
            var query = new GetQuestion(questionId);
            return await _mediator.Send(query, cancellationToken);
        }
    }
}
