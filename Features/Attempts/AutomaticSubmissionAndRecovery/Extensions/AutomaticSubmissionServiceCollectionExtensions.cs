using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;
using Hangfire;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Extensions
{
    public static class AutomaticSubmissionServiceCollectionExtensions
    {
        public static IServiceCollection AddAutomaticSubmission(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection")));

            services.AddHangfireServer();

            return services;
        }

        public static WebApplication UseAutomaticSubmissionRecovery(this WebApplication app)
        {
            var recurringJobs = app.Services.GetRequiredService<IRecurringJobManager>();

            recurringJobs.AddOrUpdate<OverdueAttemptsRecoveryJob>(
                "overdue-attempts-recovery",
                job => job.ExecuteAsync(CancellationToken.None),
                "*/5 * * * *");

            return app;
        }
    }
}
