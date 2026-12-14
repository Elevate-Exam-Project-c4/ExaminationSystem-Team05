using exam_system.Features.Quizzes.AdminUpdateQuiz.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public  record AdminUpdateQuizCommand(AdminUpdateQuizDTO AdminUpdateQuizDTO)
    : IRequest<RequestResponse<Guid>>;
