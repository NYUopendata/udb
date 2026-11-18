using IP.Verification.Application.Authorization;
using IP.Verification.Application.Reminders;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed record ReminderRuntime(ReminderStatusReadService? Reads);

internal static class ReminderRegistration
{
    public static IServiceCollection AddReminders(this IServiceCollection services)
    {
        services.AddScoped<ReminderRuntime>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (options.Mode != "IsolatedSql") return new(null);
            var repository = new SqlReminderStatusRepository(new(options.ConnectionString, options.ExpectedMachine));
            return new(new(provider.GetRequiredService<ResourceAuthorizer>(), repository));
        });
        return services;
    }
}
