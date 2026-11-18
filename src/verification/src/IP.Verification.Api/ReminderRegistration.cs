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
        services.AddScoped<ReminderRuntime>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (options.Mode != "IsolatedSql") return new(null);
            var database = new IsolatedSqlDatabase(options.ConnectionString, options.ExpectedMachine);
            var authorizer = provider.GetRequiredService<ResourceAuthorizer>();
            var lists = provider.GetRequiredService<IOptions<ConfigurationListOptions>>().Value;
            ReminderListService? list = lists.Mode == "Enabled" ? new(authorizer,
                new SqlReminderListRepository(database), new AesPageTokenCodec(Convert.FromBase64String(lists.TokenKeyBase64)),
                new ConfigurationListPolicy(lists.DefaultPageSize, lists.MaximumPageSize,
                    TimeSpan.FromSeconds(lists.TokenLifetimeSeconds)), provider.GetRequiredService<TimeProvider>()) : null;
            var progress = provider.GetRequiredService<IOptions<SchoolProgressOptions>>().Value;
            ReminderCreateService? create = progress.Mode == "Enabled" ? new(authorizer,
                provider.GetRequiredService<ISchoolProgressReadRepository>(), new SqlReminderRequestJournal(database),
                new SchoolProgressReadPolicy(TimeSpan.FromSeconds(progress.MaximumSnapshotAgeSeconds)),
                provider.GetRequiredService<TimeProvider>()) : null;
            return new(new(authorizer, new SqlReminderStatusRepository(database)), list, create);
        });
        return services;
    }
}
