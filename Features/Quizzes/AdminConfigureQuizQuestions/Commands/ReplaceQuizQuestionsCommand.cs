using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;

public sealed record ReplaceQuizQuestionsCommand(Guid QuizId, List<QuizQuestionItemDto> Questions)
    : IRequest<RequestResponse>;
