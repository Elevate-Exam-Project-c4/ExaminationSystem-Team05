namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries
{
    public enum AttemptExpiryState
    {
        Due,
        NotDue,
        AlreadyFinalized
    }

    public sealed record AttemptExpiryResult(AttemptExpiryState State, DateTime Deadline);
}
