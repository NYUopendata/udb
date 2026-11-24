using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Reminders;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed record ReminderRuntime(ReminderStatusReadService? Reads, ReminderListService? Lists = null,
    ReminderCreateService? Creates = null);

internal static class ReminderRegistration
{
    public static IServiceCollection AddReminders(this IServiceCollection services)
    {
        // Reminder journals are not yet migrated to the legacy persistence path; endpoints stay unavailable.
        services.AddScoped<ReminderRuntime>(_ => new(null));
        return services;
    }
}
