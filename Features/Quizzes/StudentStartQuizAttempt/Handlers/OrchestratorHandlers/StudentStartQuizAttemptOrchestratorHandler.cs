//using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
//using exam_system.Features.Quizzes.StudentStartQuizAttempt.Orchestrators;
//using exam_system.Features.Shared;
//using MediatR;

//namespace exam_system.Features.Quizzes.StudentStartQuizAttempt.Handlers.OrchestratorHandlers
//{
//    public class StudentStartQuizAttemptOrchestratorHandler(IMediator mediator) : IRequestHandler<StudentStartQuizAttemptOrchestrator, RequestResponse>
//    {
//        public async Task<RequestResponse> Handle(StudentStartQuizAttemptOrchestrator request, CancellationToken cancellationToken)
//        {
//            var result = await mediator.Send(new GetStudentIdQuery());
            
//        }
//    }
//}
