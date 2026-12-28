using exam_system.Features.Diplomas.GetStudentDashboard.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Validators;

public sealed class GetStudentDashboardOrchestratorValidator : AbstractValidator<GetStudentDashboardOrchestrator>
{
    public GetStudentDashboardOrchestratorValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
    }
}
