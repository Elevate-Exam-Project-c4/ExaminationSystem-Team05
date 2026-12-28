using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt;

// Automatic submission. The saved Deadline is the schedule, so it survives restarts
// and each attempt is submitted once (only InProgress attempts are picked up).
public class AutoSubmitService(IServiceScopeFactory scopes, ILogger<AutoSubmitService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(15);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(Interval);
        do
        {
            try
            {
                using var scope = scopes.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                await mediator.Send(new FinalizeExpiredAttemptsCommand(null), ct);
                await uow.SaveChangesAsync(ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                logger.LogError(ex, "Auto-submission of expired attempts failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(ct));
    }
}
