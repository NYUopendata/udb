using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class ConfigurationListOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int DefaultPageSize { get; set; }
    public int MaximumPageSize { get; set; }
    public int TokenLifetimeSeconds { get; set; }
    public string TokenKeyBase64 { get; set; } = "";
    public bool IsValid()
    {
        if (Mode == "Unconfigured") return true;
        if (Mode != "Enabled" || DefaultPageSize <= 0 || MaximumPageSize < DefaultPageSize || TokenLifetimeSeconds <= 0 || string.IsNullOrEmpty(TokenKeyBase64)) return false;
        try { return Convert.FromBase64String(TokenKeyBase64).Length == 32; }
        catch (FormatException) { return false; }
    }
}

// Absence is explicit: other APIs may start without enabling configuration lists.
public sealed record ConfigurationListRuntime(ConfigurationListService? Service);
internal static class ConfigurationListRegistration
{
    public static IServiceCollection AddConfigurationLists(this IServiceCollection services)
    {
        services.AddOptions<ConfigurationListOptions>().BindConfiguration("VerificationLists")
            .Validate(o => o.IsValid(), "Invalid verification list configuration.").ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<ConfigurationListRuntime>(provider =>
        {
            var o = provider.GetRequiredService<IOptions<ConfigurationListOptions>>().Value;
            if (o.Mode == "Unconfigured") return new(null);
            return new(new(provider.GetRequiredService<ResourceAuthorizer>(), provider.GetRequiredService<IConfigurationListRepository>(),
                new AesPageTokenCodec(Convert.FromBase64String(o.TokenKeyBase64)),
                new(o.DefaultPageSize, o.MaximumPageSize, TimeSpan.FromSeconds(o.TokenLifetimeSeconds)), provider.GetRequiredService<TimeProvider>()));
        });
        return services;
    }
}
