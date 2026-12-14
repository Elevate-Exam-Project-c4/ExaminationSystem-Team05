using exam_system.Features.Quizzes.AdminCreateQuiz.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands;

public  record AdminCreateQuizCommand(AdminCreateQuizDTO AdminCreateQuizDTO)
    : IRequest<RequestResponse<Guid>>;
